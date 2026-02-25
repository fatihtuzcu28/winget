use serde::{Deserialize, Serialize};
use std::fs;
use std::io::{BufRead, BufReader};
use std::process::{Command, Stdio};
use tauri::{Emitter, Manager};

#[derive(Serialize, Deserialize, Clone)]
pub struct PackageItem {
    pub name: String,
    pub id: String,
}

#[tauri::command]
fn debug_winget() -> Result<String, String> {
    let output = Command::new("powershell")
        .args(["-NoProfile", "-Command", "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8; winget upgrade --accept-source-agreements --disable-interactivity"])
        .output()
        .map_err(|e| format!("Failed: {}", e))?;

    let stdout = String::from_utf8_lossy(&output.stdout).to_string();
    let stderr = String::from_utf8_lossy(&output.stderr).to_string();
    Ok(format!("=== STDOUT ===\n{}\n=== STDERR ===\n{}", stdout, stderr))
}

#[tauri::command]
fn get_updates() -> Result<Vec<PackageItem>, String> {
    // Use PowerShell to force UTF-8 output encoding
    let output = Command::new("powershell")
        .args(["-NoProfile", "-Command", "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8; winget upgrade --accept-source-agreements --disable-interactivity"])
        .output()
        .map_err(|e| format!("Failed to run winget: {}", e))?;

    let stdout = String::from_utf8_lossy(&output.stdout).to_string();

    // Strip ANSI/VT100 escape sequences and control characters
    let clean: String = strip_ansi(&stdout);
    let lines: Vec<&str> = clean.lines().collect();

    let mut packages: Vec<PackageItem> = Vec::new();
    let mut parsing_started = false;
    let mut name_start: usize = 0;
    let mut id_start: Option<usize> = None;
    let mut version_start: Option<usize> = None;

    for (i, line) in lines.iter().enumerate() {
        let trimmed = line.trim();
        
        // Skip empty lines and progress indicators
        if trimmed.is_empty() || trimmed.len() <= 3 {
            continue;
        }

        // Look for header line - support both English and Turkish
        let line_lower = line.to_lowercase();
        let has_name = line_lower.contains("name") || line_lower.contains("ad");
        let has_id = line_lower.contains("id") || line_lower.contains("kimlik");
        
        if has_name && has_id && !parsing_started {
            // Find column positions - try both English and Turkish
            name_start = 0;
            id_start = line.find("Id")
                .or_else(|| line.find("Kimlik"))
                .or_else(|| line.find("ID"));
            
            version_start = line.find("Version")
                .or_else(|| line.find("Sürüm"));
            
            // Check next line for dashes
            if i + 1 < lines.len() {
                let next_line = lines[i + 1].trim();
                if next_line.starts_with("---") || next_line.starts_with("━") {
                    parsing_started = true;
                }
            }
            continue;
        }

        // Skip the dash/separator line
        if trimmed.starts_with("---") || trimmed.starts_with("━") {
            continue;
        }

        if !parsing_started {
            continue;
        }

        // Skip summary lines
        if trimmed.contains("upgrade") && (trimmed.contains("available") || trimmed.contains("kullanılabilir")) {
            break;
        }
        if trimmed.contains("yükseltilebilir") || trimmed.contains("yükseltme") {
            break;
        }

        // Parse package line
        if let Some(id_idx) = id_start {
            if line.len() <= id_idx {
                continue;
            }

            // Extract name (from start to Id column)
            let name = line[name_start..id_idx].trim().to_string();
            
            // Extract id (from Id column to Version column or end)
            let id_end = version_start.unwrap_or(line.len());
            let id_part = if line.len() > id_idx {
                line[id_idx..id_end.min(line.len())].trim()
            } else {
                continue;
            };
            
            // ID is the first word (no spaces)
            let id = id_part.split_whitespace()
                .next()
                .unwrap_or("")
                .to_string();

            // Validate: name and id must not be empty, id should contain a dot
            if !name.is_empty() && !id.is_empty() && id.contains('.') {
                packages.push(PackageItem { name, id });
            }
        }
    }

    Ok(packages)
}

fn strip_ansi(s: &str) -> String {
    let mut result = String::new();
    let mut chars = s.chars().peekable();
    while let Some(c) = chars.next() {
        if c == '\x1b' {
            // Skip ESC sequences
            if let Some(&next) = chars.peek() {
                if next == '[' {
                    chars.next();
                    // consume until we hit a letter
                    while let Some(&inner) = chars.peek() {
                        chars.next();
                        if inner.is_ascii_alphabetic() {
                            break;
                        }
                    }
                    continue;
                }
            }
            continue;
        }
        // Skip other control chars except newline, carriage return, tab
        if c.is_control() && c != '\n' && c != '\r' && c != '\t' {
            continue;
        }
        result.push(c);
    }
    result
}

#[tauri::command]
async fn run_upgrade(
    id: String,
    auto_confirm: bool,
    app: tauri::AppHandle,
) -> Result<String, String> {
    let mut args = vec![
        "upgrade".to_string(),
        "--exact".to_string(),
        "--id".to_string(),
        id.clone(),
        "--include-unknown".to_string(),
    ];

    if auto_confirm {
        args.push("--accept-package-agreements".to_string());
        args.push("--accept-source-agreements".to_string());
    }

    let mut child = Command::new("winget.exe")
        .args(&args)
        .stdout(Stdio::piped())
        .stderr(Stdio::piped())
        .spawn()
        .map_err(|e| format!("Failed to run winget: {}", e))?;

    let stdout = child.stdout.take().ok_or("Failed to capture stdout")?;
    let stderr = child.stderr.take().ok_or("Failed to capture stderr")?;

    let app_clone = app.clone();
    std::thread::spawn(move || {
        let reader = BufReader::new(stdout);
        for line in reader.lines() {
            if let Ok(line) = line {
                let _ = app_clone.emit("upgrade-output", line);
            }
        }
    });

    let app_clone = app.clone();
    std::thread::spawn(move || {
        let reader = BufReader::new(stderr);
        for line in reader.lines() {
            if let Ok(line) = line {
                let _ = app_clone.emit("upgrade-output", line);
            }
        }
    });

    let output = child
        .wait_with_output()
        .map_err(|e| format!("Failed to wait for winget: {}", e))?;

    let stdout = String::from_utf8_lossy(&output.stdout).to_string();
    let stderr = String::from_utf8_lossy(&output.stderr).to_string();

    Ok(format!("{}\n{}", stdout, stderr))
}

#[tauri::command]
fn load_hidden_updates() -> Vec<String> {
    match fs::read_to_string("hidden_updates.txt") {
        Ok(content) => content
            .lines()
            .filter(|l| !l.trim().is_empty())
            .map(|l| l.trim().to_string())
            .collect(),
        Err(_) => Vec::new(),
    }
}

#[tauri::command]
fn save_hidden_updates(ids: Vec<String>) -> Result<(), String> {
    fs::write("hidden_updates.txt", ids.join("\n"))
        .map_err(|e| format!("Failed to save: {}", e))
}

#[tauri::command]
fn load_settings() -> String {
    fs::read_to_string("settings.ini")
        .unwrap_or_else(|_| "TR".to_string())
        .trim()
        .to_string()
}

#[tauri::command]
fn save_settings(lang: String) -> Result<(), String> {
    fs::write("settings.ini", &lang).map_err(|e| format!("Failed to save: {}", e))
}

#[cfg_attr(mobile, tauri::mobile_entry_point)]
pub fn run() {
    tauri::Builder::default()
        .plugin(tauri_plugin_opener::init())
        .invoke_handler(tauri::generate_handler![
            get_updates,
            debug_winget,
            run_upgrade,
            load_hidden_updates,
            save_hidden_updates,
            load_settings,
            save_settings
        ])
        .run(tauri::generate_context!())
        .expect("error while running tauri application");
}

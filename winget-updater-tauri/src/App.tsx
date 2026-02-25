import { useState, useEffect, useRef } from "react";
import { invoke } from "@tauri-apps/api/core";
import { listen } from "@tauri-apps/api/event";
import { t, langNames, LangKey } from "./i18n";
import "./App.css";

interface PackageItem {
  name: string;
  id: string;
}

function App() {
  const [lang, setLang] = useState<LangKey>("TR");
  const [packages, setPackages] = useState<PackageItem[]>([]);
  const [checked, setChecked] = useState<Set<string>>(new Set());
  const [hidden, setHidden] = useState<string[]>([]);
  const [output, setOutput] = useState("");
  const [loading, setLoading] = useState(false);
  const [updating, setUpdating] = useState(false);
  const [autoConfirm, setAutoConfirm] = useState(true);
  const [showSettings, setShowSettings] = useState(false);
  const [showHidden, setShowHidden] = useState(false);
  const [contextMenu, setContextMenu] = useState<{ x: number; y: number; pkg: PackageItem } | null>(null);
  const outputRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    (async () => {
      const savedLang = await invoke<string>("load_settings");
      if (["TR", "EN", "DE", "RU"].includes(savedLang)) {
        setLang(savedLang as LangKey);
      }
      const hiddenList = await invoke<string[]>("load_hidden_updates");
      setHidden(hiddenList);

      // Listen for real-time upgrade output
      const unlisten = await listen<string>("upgrade-output", (event) => {
        appendOutput(event.payload);
      });

      return () => {
        unlisten();
      };
    })();
  }, []);

  useEffect(() => {
    if (outputRef.current) {
      outputRef.current.scrollTop = outputRef.current.scrollHeight;
    }
  }, [output]);

  const appendOutput = (text: string) => {
    setOutput((prev) => prev + text + "\n");
  };

  const findUpdates = async () => {
    setLoading(true);
    setPackages([]);
    setChecked(new Set());
    setOutput("");
    appendOutput(t(lang, "msgSearching"));

    try {
      // Debug: show raw output first
      const debugOutput = await invoke<string>("debug_winget");
      appendOutput("\n=== HAM ÇIKTI ===");
      appendOutput(debugOutput);
      appendOutput("=== SON ===\n");

      const result = await invoke<PackageItem[]>("get_updates");
      appendOutput(`\nadet güncellenebilir program bulundu: ${result.length} paket`);
      
      // Debug: show what was parsed
      if (result.length > 0) {
        appendOutput("\n=== Bulunan Paketler ===");
        result.forEach(p => {
          appendOutput(`- ${p.name} (${p.id})`);
        });
        appendOutput("=== ===\n");
      }
      
      const filtered = result.filter((p) => !hidden.includes(p.id));
      setPackages(filtered);
      const allIds = new Set(filtered.map((p) => p.id));
      setChecked(allIds);

      if (filtered.length > 0) {
        appendOutput(`\n${filtered.length} ${t(lang, "msgFound")}`);
      } else {
        appendOutput(`\n${t(lang, "msgNotFound")}`);
      }
    } catch (err: any) {
      appendOutput(`\n${t(lang, "msgError")} ${err}`);
    } finally {
      setLoading(false);
    }
  };

  const updateSelected = async () => {
    const selectedPkgs = packages.filter((p) => checked.has(p.id));
    if (selectedPkgs.length === 0) {
      alert(t(lang, "msgSelectWarning"));
      return;
    }

    setUpdating(true);
    setOutput("");

    for (const pkg of selectedPkgs) {
      appendOutput(`\n>>> ${t(lang, "msgUpgrading")} ${pkg.name} (${pkg.id})`);
      try {
        const result = await invoke<string>("run_upgrade", {
          id: pkg.id,
          autoConfirm,
        });
        appendOutput(result);
      } catch (err: any) {
        appendOutput(`${t(lang, "msgError")} ${err}`);
      }
    }

    appendOutput(`\n${t(lang, "msgDone")}`);
    setUpdating(false);
  };

  const toggleCheck = (id: string) => {
    setChecked((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  };

  const selectAll = () => setChecked(new Set(packages.map((p) => p.id)));
  const deselectAll = () => setChecked(new Set());

  const hidePackage = async (pkg: PackageItem) => {
    const newHidden = [...hidden, pkg.id];
    setHidden(newHidden);
    setPackages((prev) => prev.filter((p) => p.id !== pkg.id));
    setChecked((prev) => {
      const next = new Set(prev);
      next.delete(pkg.id);
      return next;
    });
    await invoke("save_hidden_updates", { ids: newHidden });
    appendOutput(`\n'${pkg.name}' ${t(lang, "msgHiddenInfo")}`);
    setContextMenu(null);
  };

  const unhidePackage = async (id: string) => {
    const newHidden = hidden.filter((h) => h !== id);
    setHidden(newHidden);
    await invoke("save_hidden_updates", { ids: newHidden });
  };

  const changeLanguage = async (newLang: LangKey) => {
    setLang(newLang);
    await invoke("save_settings", { lang: newLang });
    setShowSettings(false);
  };

  const isWorking = loading || updating;

  return (
    <div className="app" onClick={() => setContextMenu(null)}>
      {/* Header */}
      <header className="header">
        <div className="header-left">
          <img src="/icon.png" alt="icon" className="app-icon" onError={(e) => (e.currentTarget.style.display = "none")} />
          <div>
            <h1 className="app-title">{t(lang, "appTitle")}</h1>
            <p className="app-subtitle">{t(lang, "infoLabel")}</p>
          </div>
        </div>
      </header>

      {/* Toolbar */}
      <div className="toolbar">
        <button className="btn btn-outline" onClick={findUpdates} disabled={isWorking}>
          {loading ? "⏳" : "🔍"} {t(lang, "btnRefresh")}
        </button>
        <button className="btn btn-primary" onClick={updateSelected} disabled={isWorking || checked.size === 0}>
          🚀 {t(lang, "btnUpgrade")}
        </button>
        <button className="btn btn-outline" onClick={() => setShowHidden(true)}>
          👁️ {t(lang, "btnManageHidden")}
        </button>
        <button className="btn btn-outline" onClick={() => setShowSettings(true)}>
          ⚙️ {t(lang, "btnSettings")}
        </button>
        <label className="auto-confirm">
          <input type="checkbox" checked={autoConfirm} onChange={(e) => setAutoConfirm(e.target.checked)} />
          {t(lang, "chkAutoConfirm")}
        </label>
      </div>

      {/* Package List */}
      <div className="package-list">
        {packages.length > 0 && (
          <div className="list-actions">
            <button className="btn-link" onClick={selectAll}>{t(lang, "selectAll")}</button>
            <span className="separator">|</span>
            <button className="btn-link" onClick={deselectAll}>{t(lang, "deselectAll")}</button>
            <span className="count-badge">{checked.size}/{packages.length}</span>
          </div>
        )}
        <div className="list-container">
          {packages.map((pkg) => (
            <div
              key={pkg.id}
              className={`package-row ${checked.has(pkg.id) ? "selected" : ""}`}
              onContextMenu={(e) => {
                e.preventDefault();
                setContextMenu({ x: e.clientX, y: e.clientY, pkg });
              }}
            >
              <label className="package-label">
                <input
                  type="checkbox"
                  checked={checked.has(pkg.id)}
                  onChange={() => toggleCheck(pkg.id)}
                />
                <span className="package-name">{pkg.name}</span>
                <span className="package-id">{pkg.id}</span>
              </label>
            </div>
          ))}
          {packages.length === 0 && !loading && (
            <div className="empty-state">
              <span className="empty-icon">📦</span>
              <p>{t(lang, "btnRefresh")}</p>
            </div>
          )}
          {loading && (
            <div className="empty-state">
              <div className="spinner"></div>
              <p>{t(lang, "msgSearching")}</p>
            </div>
          )}
        </div>
      </div>

      {/* Console Output */}
      <div className="console" ref={outputRef}>
        <pre>{output || ">"}</pre>
      </div>

      {/* Context Menu */}
      {contextMenu && (
        <div
          className="context-menu"
          style={{ top: contextMenu.y, left: contextMenu.x }}
          onClick={(e) => e.stopPropagation()}
        >
          <button onClick={() => hidePackage(contextMenu.pkg)}>
            🚫 {t(lang, "ctxHideUpdate")}
          </button>
        </div>
      )}

      {/* Settings Modal */}
      {showSettings && (
        <div className="modal-overlay" onClick={() => setShowSettings(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h2>⚙️ {t(lang, "btnSettings")}</h2>
            <div className="settings-row">
              <label>{t(lang, "language")}:</label>
              <div className="lang-buttons">
                {(Object.keys(langNames) as LangKey[]).map((key) => (
                  <button
                    key={key}
                    className={`btn-lang ${lang === key ? "active" : ""}`}
                    onClick={() => changeLanguage(key)}
                  >
                    {langNames[key]}
                  </button>
                ))}
              </div>
            </div>
            <button className="btn btn-outline modal-close" onClick={() => setShowSettings(false)}>
              {t(lang, "close")}
            </button>
          </div>
        </div>
      )}

      {/* Hidden Updates Modal */}
      {showHidden && (
        <div className="modal-overlay" onClick={() => setShowHidden(false)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h2>👁️ {t(lang, "manageHiddenTitle")}</h2>
            {hidden.length === 0 ? (
              <p className="no-hidden">{t(lang, "noHidden")}</p>
            ) : (
              <div className="hidden-list">
                {hidden.map((id) => (
                  <div key={id} className="hidden-row">
                    <span>{id}</span>
                    <button className="btn-unhide" onClick={() => unhidePackage(id)}>
                      {t(lang, "btnUnhide")}
                    </button>
                  </div>
                ))}
              </div>
            )}
            <button className="btn btn-outline modal-close" onClick={() => setShowHidden(false)}>
              {t(lang, "close")}
            </button>
          </div>
        </div>
      )}
    </div>
  );
}

export default App;

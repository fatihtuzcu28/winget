Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$form = New-Object System.Windows.Forms.Form
$form.Text = "Winget Toplu Güncelleme Aracı"
$form.Size = New-Object System.Drawing.Size(600, 450)
$form.StartPosition = "CenterScreen"
$form.FormBorderStyle = "FixedDialog"
$form.MaximizeBox = $false

$label = New-Object System.Windows.Forms.Label
$label.Text = "Tüm programları güncellemek için aşağıdaki butona tıklayın."
$label.Location = New-Object System.Drawing.Point(20, 20)
$label.AutoSize = $true
$label.Font = New-Object System.Drawing.Font("Segoe UI", 10, [System.Drawing.FontStyle]::Bold)
$form.Controls.Add($label)

$btnUpgrade = New-Object System.Windows.Forms.Button
$btnUpgrade.Text = "Tümünü Güncelle"
$btnUpgrade.Location = New-Object System.Drawing.Point(20, 50)
$btnUpgrade.Size = New-Object System.Drawing.Size(150, 40)
$btnUpgrade.BackColor = [System.Drawing.Color]::LightBlue
$btnUpgrade.Font = New-Object System.Drawing.Font("Segoe UI", 10, [System.Drawing.FontStyle]::Bold)
$form.Controls.Add($btnUpgrade)

$chkAutoConfirm = New-Object System.Windows.Forms.CheckBox
$chkAutoConfirm.Text = "Anlaşmaları ve Onayları Otomatik Kabul Et (Confirm Otomatik İşaretle)"
$chkAutoConfirm.Location = New-Object System.Drawing.Point(190, 60)
$chkAutoConfirm.AutoSize = $true
$chkAutoConfirm.Checked = $true # Otomatik işaretle kuralı için
$chkAutoConfirm.Font = New-Object System.Drawing.Font("Segoe UI", 9)
$form.Controls.Add($chkAutoConfirm)

$txtOutput = New-Object System.Windows.Forms.TextBox
$txtOutput.Location = New-Object System.Drawing.Point(20, 100)
$txtOutput.Size = New-Object System.Drawing.Size(540, 280)
$txtOutput.Multiline = $true
$txtOutput.ScrollBars = "Vertical"
$txtOutput.ReadOnly = $true
$txtOutput.Font = New-Object System.Drawing.Font("Consolas", 9)
$txtOutput.BackColor = [System.Drawing.Color]::Black
$txtOutput.ForeColor = [System.Drawing.Color]::LightGray
$form.Controls.Add($txtOutput)

$btnUpgrade.Add_Click({
    $btnUpgrade.Enabled = $false
    $txtOutput.Text = "Güncelleme başlatılıyor... Lütfen bekleyin.`r`n"
    $form.Update()

    $args = "upgrade --all --include-unknown"
    if ($chkAutoConfirm.Checked) {
        $args += " --accept-package-agreements --accept-source-agreements"
    }

    # Asenkron bir işlem başlatmak GUI'yi dondurabilir, burada basit bir şekilde yakalıyoruz.
    # Çıktıları anlık almak için Process sınıfını kullanıyoruz.
    
    $proc = New-Object System.Diagnostics.Process
    $proc.StartInfo.FileName = "winget.exe"
    $proc.StartInfo.Arguments = $args
    $proc.StartInfo.UseShellExecute = $false
    $proc.StartInfo.RedirectStandardOutput = $true
    $proc.StartInfo.RedirectStandardError = $true
    $proc.StartInfo.CreateNoWindow = $true
    
    $proc.StartInfo.StandardOutputEncoding = [System.Text.Encoding]::UTF8

    $outEvent = Register-ObjectEvent -InputObject $proc -EventName OutputDataReceived -Action {
        $line = $Event.SourceEventArgs.Data
        if ($line) {
            $form.Invoke([action]{
                $txtOutput.AppendText($line + "`r`n")
                $txtOutput.SelectionStart = $txtOutput.TextLength
                $txtOutput.ScrollToCaret()
            })
        }
    }
    
    $errEvent = Register-ObjectEvent -InputObject $proc -EventName ErrorDataReceived -Action {
        $line = $Event.SourceEventArgs.Data
        if ($line) {
            $form.Invoke([action]{
                $txtOutput.AppendText("HATA: " + $line + "`r`n")
                $txtOutput.SelectionStart = $txtOutput.TextLength
                $txtOutput.ScrollToCaret()
            })
        }
    }

    $proc.Start() | Out-Null
    $proc.BeginOutputReadLine()
    $proc.BeginErrorReadLine()

    # GUI dondurmamak adına bir döngü ile süreci bekliyoruz
    while (!$proc.HasExited) {
        [System.Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 100
    }

    $txtOutput.AppendText("`r`nİşlem tamamlandı!`r`n")
    $btnUpgrade.Enabled = $true
    
    Unregister-Event -SourceIdentifier $outEvent.Name
    Unregister-Event -SourceIdentifier $errEvent.Name
})

$form.ShowDialog()

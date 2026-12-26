. ./_chk/ui.ps1
$exe=(gi Chat-WPF/bin/Release/*/Chat-WPF.exe).FullName; $p=Start-App $exe; $w=Win $p; Shot start
$t=Find $w 'TextBoxCH' 'id'; $t.SetFocus(); Start-Sleep -Milliseconds 300; Keys 'Salam test'; Press (Find $w 'SendButton' 'id'); Start-Sleep 3
$x=Texts $w; Check ($x -like '*Salam test*') 'my message shown'; Shot sent; "$x"
$t.SetFocus(); Keys 'ikinci{ENTER}'; Start-Sleep 3; Check ((Texts $w) -like '*ikinci*') 'enter sends'
$s=Find $w 'usernameText' 'id'; $s.SetFocus(); Keys 'lara'; $c=New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty,[System.Windows.Automation.ControlType]::ListItem); $l=$w.FindAll($TS::Descendants,$c); Check ($l.Count -eq 1) "search -> $($l.Count)"; Shot search
SetVal $s ''; Press (Find $w 'SearchButton' 'id'); $q=Find $w 'ChatSearch' 'id'; $q.SetFocus(); Keys 'lara'; Shot chatsearch; $all=$w.FindAll($TS::Descendants,$c).Count; Check ($all -eq 5) "contacts back -> $all"
Press (Find $w 'SearchButton' 'id'); $q=Find $w 'ChatSearch' 'id'; Check ($null -eq $q) 'search closes'; $p.CloseMainWindow()|Out-Null; $p.WaitForExit(5000)|Out-Null; Check ($p.HasExited -and $p.ExitCode -eq 0) 'closes'
$p=Start-App $exe; $w=Win $p; Check ((Texts $w) -like '*Salam test*') 'kept after restart'; Done

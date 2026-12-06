param(
    [Parameter(Mandatory=$true)][ValidatePattern('^[0-9A-Za-zА-Яа-я_-]+$')][string]$Workplace,
    [Parameter(Mandatory=$true)][ValidatePattern('^[A-Za-zА-Яа-яЁё-]+$')][string]$Surname
)
# Создает дополнительные копии с именами по вариативной части; исходные файлы сохраняются.
$ErrorActionPreference='Stop'
foreach($folder in @('BikeDrive_Exam\BikeDrive_Exam','Игрушки','Строительные материалы')) {
    $project=Join-Path $PSScriptRoot $folder
    Copy-Item -LiteralPath (Join-Path $project 'db\user.bak') -Destination (Join-Path $project "db\user $Workplace.bak")
    foreach($ext in @('drawio','pdf')) {
        Copy-Item -LiteralPath (Join-Path $project "docs\ДиаграммаПрецедентов.$ext") -Destination (Join-Path $project "docs\$Workplace ДиаграммаПрецедентов $Surname.$ext")
    }
    foreach($ext in @('docx','pdf')) {
        Copy-Item -LiteralPath (Join-Path $project "docs\ТестовыеСценарии.$ext") -Destination (Join-Path $project "docs\$Workplace ТестовыеСценарии $Surname.$ext")
    }
    Copy-Item -LiteralPath (Join-Path $project 'docs\РКБД.pdf') -Destination (Join-Path $project "docs\$Workplace РКБД $Surname.pdf")
}
Write-Output 'Копии созданы. Заполните ФИО и группу в общем отчете и README.'

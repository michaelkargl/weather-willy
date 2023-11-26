$BuildConfiguration='Release'.toLower()
$MainProjectName = 'MeadowSqlite'

dotnet run --project $MainProjectName --configuration $BuildConfiguration

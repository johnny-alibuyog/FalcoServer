# choco install firacode
# choco install cascadiacode
# dotnet add package FSharpPlus
# dotnet add package FSharp.SystemTextJson --version 1.1.23
# dotnet add package Microsoft.Data.Sqlite
# dotnet add package Dapper.FSharp



dotnet new tool-manifest
dotnet tool install fantomas

{
    "editor.inlayHints.enabled": "offUnlessPressed",
    "editor.fontFamily": "'Fira Code', 'Cascadia Code'",
    "editor.fontLigatures": true,
    "[fsharp]": {
        "editor.defaultFormatter": "paolodellepiane.fantomas-fmt",
        "editor.formatOnSave": true
    },
    "files.associations": {
        "*.fs": "fsharp"
    },
}



# Query Expression (https://learn.microsoft.com/en-us/dotnet/fsharp/language-reference/query-expressions)
# SQL Database Projects (https://learn.microsoft.com/en-us/sql/azure-data-studio/extensions/sql-database-project-extension?view=sql-server-ver16)
# Azure Data Studio 
#    (https://learn.microsoft.com/en-us/sql/azure-data-studio/?view=sql-server-ver16) 
#    (https://www.linkedin.com/learning/azure-data-studio-essential-training-15050110/)
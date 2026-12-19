FOCUS ISLAND — prototype Windows

Ce dossier contient une première base WPF (.NET 8) :
- barre flottante centrée en haut de l'écran ;
- agrandissement au survol ;
- modes Normal, Gaming, Focus et Cinéma ;
- lancement de Steam, YouTube, ENT et Canal+ ;
- minuteur Pomodoro de 25 minutes.

Prérequis :
- Windows 10/11 ;
- .NET 8 SDK (pour compiler).

Compilation :
1. Ouvrir PowerShell dans le dossier qui contient FocusIsland.csproj.
2. Exécuter : dotnet build -c Release
3. Pour créer un EXE autonome :
   dotnet publish -c Release -r win-x64 --self-contained true
      /p:PublishSingleFile=true
4. L'EXE sera dans bin\Release\net8.0-windows\win-x64\publish\

Limites du prototype :
- Le titre/pochette du média YouTube/Spotify, les notifications Windows et les métriques CPU/GPU ne sont pas encore connectés.
- Le mode Cinéma ouvre Canal+ mais ne change pas encore la sortie audio : il faut d'abord relever le nom exact du périphérique USB dans Windows.
- Les boutons lancent les applications/sites via les associations Windows par défaut.

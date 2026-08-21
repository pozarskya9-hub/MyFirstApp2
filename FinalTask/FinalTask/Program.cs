using FinalTask.Casino;
using FinalTask.Services;

var saveLoadService = new FileSystemSaveLoadService<PlayerProfile>("SaveData");
var casino = new Casino(saveLoadService);

casino.StartGame();
namespace PackMan.Repositories;
using Models;

public interface ISettingsRepository {

  public Settings? GetSettingsById(int id);

  public void AddSettings(Settings Settings);

  public void UpdateSettings(Settings Settings);

}

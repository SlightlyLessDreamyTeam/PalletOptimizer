using PackMan.Data;
using PackMan.Models;

namespace PackMan.Repositories {
  public class SettingsRepository : ISettingsRepository {

    private readonly PackManDbContext _context;
    public SettingsRepository(PackManDbContext context) {
      _context = context;
    }
    public Settings? GetSettingsById(int id) {
      return _context.Settings.FirstOrDefault(e => e.Id == id);
    }
    public void AddSettings(Settings Settings) {
      _context.Settings.Add(Settings);
      _context.SaveChanges();
    }
    public void UpdateSettings(Settings Settings) {
      _context.Settings.Update(Settings);
      _context.SaveChanges();
    }
  }
}

using SQLite;

namespace maui.Models
{
    [Table("UserSettings")]
    public class UserSetting
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, Unique]
        public string SettingKey { get; set; }

        public string SettingValue { get; set; }
    }
}

using GladeBlazor;

namespace BlazorBp.Tests;

public class GladeParserTests
{
  [Fact]
  public void GenerateBlazor()
  {
    var basepath = @"/home/wolfgang/cs/csbp/CSBP/GtkGui";
    var genpath = @"/home/wolfgang/cs/blazorbp/BlazorBp.Forms";
    var resfile = @"/home/wolfgang/cs/csbp/CSBP.Services/Resources/Messages.de.resx";
    // Generator.Generate($"{basepath}/AM/AM000Login.glade", null, resfile, genpath);
    // Generator.Generate($"{basepath}/FZ/FZ250Mileagesxxx.glade", $"{basepath}/FZ/FZ260Mileage.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/TB/TB100Diary.glade", null, resfile, genpath);
    // Generator.Generate($"{basepath}/TB/TB200Positions.glade", $"{basepath}/TB/TB210Position.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/WP/WP200Stocks.glade", $"{basepath}/WP/WP210Stock.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/WP/WP300Configurations.glade", $"{basepath}/WP/WP310Configuration.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/WP/WP250Investments.glade", $"{basepath}/WP/WP260Investment.glade", null, resfile, genpath);
    // Generator.Generate($"{basepath}/WP/WP500Prices.glade", null, $"{basepath}/WP/WP510Price.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/WP/WP100Chart.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/FZ/FZ100Statistics.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/HH/HH100Periods.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/HH/HH200Accounts.glade", null, $"{basepath}/HH/HH210Account.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/HH/HH300Events.glade", null, $"{basepath}/HH/HH310Event.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/HH/HH400Bookings.glade", null, $"{basepath}/HH/HH410Booking.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/HH/HH500Balance.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/HH/HH510Interface.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/WP/WP400Bookings.glade", null, $"{basepath}/WP/WP410Booking.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/AD/AD100Persons.glade", null, $"{basepath}/AD/AD110Person.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/AD/AD120Birthdays.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/AD/AD130Addresses.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/AD/AD200Interface.glade", null, null, resfile, genpath);
    // Generator.Generate($"{basepath}/FZ/FZ300Authors.glade", null, $"{basepath}/FZ/FZ310Author.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/FZ/FZ320Series.glade", null, $"{basepath}/FZ/FZ330Series.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/FZ/FZ340Books.glade", null, $"{basepath}/FZ/FZ350Book.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/SB/SB400Sources.glade", null, $"{basepath}/SB/SB410Source.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/SB/SB200Ancestors.glade", null, $"{basepath}/SB/SB210Ancestor.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/SB/SB300Families.glade", null, $"{basepath}/SB/SB310Family.glade", resfile, genpath);
    // Generator.Generate($"{basepath}/SB/SB220Print.glade", null, null, resfile, genpath);
    Generator.Generate($"{basepath}/SB/SB500Gedcom.glade", null, null, resfile, genpath);
  }
}

using DatabaseHelperLib;
using System.Data;

var db = new DatabaseHelper(
    server: "localhost",
    database: "hr",
    username: "root",
    password: ""
    );

if (db.TestConnection())
{
    Console.WriteLine("Koneksi Berhasil!");
}
else
{
    Console.WriteLine("Koneksi gagal!");
    return;
}

TampilkanData();

void TampilkanData()
{
    DataTable data = db.GetData("SELECT * FROM employees");

    foreach (DataRow row in data.Rows)
    {
        Console.WriteLine($"ID: {row["employee_id"]}, Nama: {row["first_name"]}");
    }
}

Console.WriteLine(" ");

CariPegawaiByID("120");

void CariPegawaiByID(string id)
{
    var paramscari = new Dictionary<string, object>
    {
        {"@employee_id",id }
    };

    DataTable data = db.GetData("SELECT * FROM employees WHERE employee_id = @employee_id", paramscari);

    foreach (DataRow row in data.Rows)
    {
        Console.WriteLine($"ID: {row["employee_id"]}, Nama: {row["first_name"]}");
    }
}

TambahPegawai();

void TambahPegawai()
{
    var paramInsert = new Dictionary<string, object>
    {
        {"@country_id","ID" },
        {"@country_name","Indonesia" },
        {"@region_id","3" }
    };

    int res = db.ExecuteQuery(
        "INSERT INTO countries (country_id, country_name, region_id) VALUES" +
        "(@country_id, @country_name, @region_id)",
        paramInsert
        );
    Console.WriteLine("Data berhasil ditambahkan");
}

UpdateCountries();

void UpdateCountries()
{
    var paramUpdate = new Dictionary<string, object>
    {
        {"@country_id","IA" },
        {"@country_name","Indonesia" },
        {"@region_id","3" }
    };

    int res = db.ExecuteQuery(
        "UPDATE countries SET country_id = @country_id WHERE country_name = @country_name",
        paramUpdate
        );
    Console.WriteLine("Berhasil diupdate");
}

HapusNegara();

void HapusNegara()
{
    var paramDelete = new Dictionary<string, object>
    {
        {"@country_id","IA" }
    };

    int res = db.ExecuteQuery(
        "DELETE FROM countries WHERE country_id = @country_id",
        paramDelete
        );
    Console.WriteLine("Berhasil dihapus");
}
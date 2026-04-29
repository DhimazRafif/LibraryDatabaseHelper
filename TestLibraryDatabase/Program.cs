using DatabaseHelperLib;
using System.Data;

var db = new DatabaseHelper(
    server: "localhost",
    database: "db_book",
    username: "root",
    password: ""
    );

bool status = true;
while (status)
{
    runThis();
}

void runThis()
{
    Console.WriteLine("Database Buku Perpustakaan");
    Console.WriteLine("1. Print Author");
    Console.WriteLine("2. Cari Author");
    Console.WriteLine("3. Tambah Author");
    Console.WriteLine("4. Hapus Data Author");
    Console.WriteLine("5. Update Data Author");
    Console.WriteLine("6. Exit");
    Console.Write("Pilihan : ");
    int pilihan = Convert.ToInt32(Console.ReadLine());

    switch (pilihan)
    {
        case 1: 
            Console.WriteLine("=== Data Author ===");
            TampilkanData();
            break;
        case 2:
            Console.Write("Masukkan ID : ");
            string idAuthor = Console.ReadLine();
            CariAuthorByID(idAuthor);
            break;
        case 3:
            Console.WriteLine("Masukkan data author");
            Console.Write("ID     : ");
            string id = Console.ReadLine();
            Console.Write("Nama   : ");
            string nama = Console.ReadLine();
            Console.Write("Negara : ");
            string negara = Console.ReadLine();
            Console.Write("Kota   : ");
            string kota = Console.ReadLine();
            TambahPegawai(id, nama, negara, kota);
            break;
        case 4:
            Console.Write("Masukkan ID yang akan dihapus : ");
            string idHapus = Console.ReadLine();
            HapusAuthor(idHapus);
            break;
        case 5:
            Console.Write("Masukkan ID Yang Di Update : ");
            string idUpdate = Console.ReadLine();
            CariAuthorByID(idUpdate);
            UpdateAuthor(idUpdate);
            break;
        case 6:
            Console.WriteLine("Program Berhenti");
            status = false;
            break;

    }
}


//Tes Koneksi
//if (db.TestConnection())
//{
//    Console.WriteLine("Koneksi Berhasil!");
//}
//else
//{
//    Console.WriteLine("Koneksi gagal!");
//    return;
//}

//TampilkanData();

void TampilkanData()
{
    DataTable data = db.GetData("SELECT * FROM author");

    Console.WriteLine($"{"ID",-11} | {"Nama",-30} | {"Country",-23} | {"Kota",-15}");

    foreach (DataRow row in data.Rows)
    {
        Console.WriteLine($"ID: {row["aut_id"],-8}| Nama: {row["aut_name"],-25}| Country: {row["country"],-15}| Kota: {row["home_city"],-15}");
    }
}

//Console.WriteLine(" ");

//CariPegawaiByID("120");

void CariAuthorByID(string id)
{
    var paramscari = new Dictionary<string, object>
    {
        {"@aut_id",id }
    };

    DataTable data = db.GetData("SELECT * FROM author WHERE aut_id = @aut_id", paramscari);

    foreach (DataRow row in data.Rows)
    {
        Console.WriteLine($"ID: {row["aut_id"],-8}| Nama: {row["aut_name"],-25}| Country: {row["country"],-15}| Kota: {row["home_city"],-15}");
    }
}

//TambahPegawai();

void TambahPegawai(string id, string nama, string negara, string kota)
{
    var paramInsert = new Dictionary<string, object>
    {
        {"@aut_id",id },
        {"@aut_name",nama },
        {"@country",negara },
        {"@home_city",kota }
    };

    int res = db.ExecuteQuery(
        "INSERT INTO author (aut_id, aut_name, country, home_city) VALUES" +
        "(@aut_id, @aut_name, @country, @home_city)",
        paramInsert
        );
    Console.WriteLine("Data berhasil ditambahkan");
}

//UpdateCountries();

void UpdateAuthor(string id)
{
    Console.WriteLine("Pilih yang diupdate : ");
    Console.WriteLine("1. Ganti Nama");
    Console.WriteLine("2. Ganti Negara");
    Console.WriteLine("3. Ganti KOta");
    string pilihan = Console.ReadLine();

    if( pilihan == "1")
    {
        Console.Write("Masukkan nama baru : ");
        string namaBaru = Console.ReadLine();
            var paramUpdate = new Dictionary<string, object>
        {
            {"@aut_id",id },
            {"@aut_name",namaBaru }
        };

            int res = db.ExecuteQuery(
                "UPDATE author SET aut_name = @aut_name WHERE aut_id = @aut_id",
                paramUpdate
                );
            Console.WriteLine("Berhasil update nama");
    }else if( pilihan == "2")
    {
        Console.Write("Masukkan negara baru : ");
        string negaraBaru = Console.ReadLine();
        var paramUpdate = new Dictionary<string, object>
        {
            {"@aut_id",id },
            {"@country",negaraBaru }
        };

        int res = db.ExecuteQuery(
            "UPDATE author SET country = @country WHERE aut_id = @aut_id",
            paramUpdate
            );
        Console.WriteLine("Berhasil update negara");
    }
    else if(pilihan == "3")
    {
        Console.Write("Masukkan kota baru : ");
        string kotaBaru = Console.ReadLine();
        var paramUpdate = new Dictionary<string, object>
        {
            {"@aut_id",id },
            {"@home_city",kotaBaru }
        };

        int res = db.ExecuteQuery(
            "UPDATE author SET home_city = @home_city WHERE aut_id = @aut_id",
            paramUpdate
            );
        Console.WriteLine("Berhasil update kota");
    }  
}



//HapusNegara();

void HapusAuthor(string id)
{
    var paramDelete = new Dictionary<string, object>
    {
        {"@aut_id",id }
    };

    int res = db.ExecuteQuery(
        "DELETE FROM author WHERE aut_id = @aut_id",
        paramDelete
        );
    Console.WriteLine("Berhasil dihapus");
}
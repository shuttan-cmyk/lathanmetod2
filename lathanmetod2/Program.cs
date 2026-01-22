int jumalahitem, hargaitem;

decimal diskon, totalbayar;

decimal hitungdiskon(int jml_item)
{
	if (jml_item == 5)
		return 50000;
	else if (jml_item == 10)
		return 75000;
	else
		return 0;
}
decimal hitungtotalbayar(int jml_item, int harga_item, decimal diskon)
{
	return jml_item * hargaitem - diskon;
}

Console.WriteLine("masukan jumalah item");
jumalahitem = int.Parse(Console.ReadLine());

Console.WriteLine("masukan harga item");
hargaitem = int.Parse(Console.ReadLine());

diskon = hitungdiskon(jumalahitem);

totalbayar = hitungtotalbayar(jumalahitem, hargaitem, diskon);

Console.WriteLine($"total bayar: Rp {totalbayar}");
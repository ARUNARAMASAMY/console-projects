using System;

public class HealthcareFacility
{
    public int Patients { get; set; }
    public int Doctors { get; set; }
    public int Nurses { get; set; }
    public int Beds { get; set; }

    public void Add()
    {
        Patients += 5;
        Doctors += 2;
        Nurses += 3;
        Beds += 10;
    }
}

public class Hospital : HealthcareFacility
{
}

public class Program
{
    public static void Main(string[] args)
    {
        Hospital hospital = new Hospital
        {
            Patients = 20,
            Doctors = 5,
            Nurses = 10,
            Beds = 30
        };

        hospital.Add();

        Console.WriteLine("Total Patients: " + hospital.Patients);
        Console.WriteLine("Total Doctors: " + hospital.Doctors);
        Console.WriteLine("Total Nurses: " + hospital.Nurses);
        Console.WriteLine("Total Beds: " + hospital.Beds);
    }
}
class Mascota
{
	private  int CodExp;

	public  int codExp
	{
		get { return codExp; }
		set { this.codExp = value; }
	}
	private int Edad;

	public int edad
	{
		get { return Edad; }
		set { this.Edad = value; }
	}
	private int Peso;

	public int peso
	{
		get { return Peso; }
		set { this.Peso = value; }
	}
	private double Temperatura;

	public  double temperatura
	{
		get { return Temperatura; }
		set { this.Temperatura = value; }
	}
	private DateTime FECHANAC;

	public DateTime fechaNac
	{
		get { return FECHANAC; }
		set { this.FECHANAC = value; }
	}
	private string Nombre;

	public string nombre
	{
		get { return Nombre; }
		set { this.Nombre = value; }
	}

	private string NombrePropietario;

	public string nombrePropietario
	{
		get { return NombrePropietario; }
		set { this.NombrePropietario = value; }
	}

	private string Telefono;

	public string telefono
	{
		get { return Telefono; }
		set { telefono = value; }
	}
	public Mascota (int codExp , int edad, int peso, double temperatura,DateTime fechaNac, string nombre , string nombrePropietario , string telefono)
	{
		this.CodExp = codExp;	
		this.Edad = edad;
		this.Peso = peso;
		this.Temperatura = temperatura;
		this.FECHANAC = fechaNac;
		this.Nombre = nombre;
		this.NombrePropietario = nombrePropietario;
		this.Telefono = telefono;
	}

	public virtual string MostrarInfo()
	{
		return
			"codigo Expediente: " + codExp + Environment.NewLine +
			"Nombre: " + nombre + Environment.NewLine +
			"peso: " + peso + Environment.NewLine +
			"TEmperatura: " + temperatura + Environment.NewLine +
			"fecha De NAcimiento: " + fechaNac + Environment.NewLine +
			"Nombre Del Propietario: " + nombrePropietario + Environment.NewLine +
			"Telefono: " + telefono + Environment.NewLine;


    }

	
}


class Program
{
    //public string ruta = File.AppendAllText(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));

	static void Main()
	{
		int opcion =0;
		do
		{
			Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");

        } while (opcion != 0);
	}
}
namespace Formularios.Models
{
    public class Solicitante
    {
        
        private string NombreCompleto;
        private int Edad; 
        private int DNI; 
        private bool Trabaja; 
        private string TipoEmpleo; 
        private double IngresoMensual; 
        private bool TieneDeudas; 
        private bool DeudaTarjetaCredito;
        private bool DeudaPrestamoBancario; 
        private bool DeudaPrestamoInformal; 
        private double MontoSolicitado; 
        private int PlazoDevolucion; 
 
        public Solicitante(string nombreCompleto, int edad, int dni, bool trabaja, string tipoEmpleo, double ingresoMensual, bool tieneDeudas, bool deudaTarjetaCredito, bool deudaPrestamoBancario, bool deudaPrestamoInformal, double montoSolicitado, int plazoDevolucion)
        {
            NombreCompleto = nombreCompleto;
            Edad = edad;
            DNI = dni;
            Trabaja = trabaja;
            TipoEmpleo = tipoEmpleo;
            IngresoMensual = ingresoMensual;
            TieneDeudas = tieneDeudas;
            DeudaTarjetaCredito = deudaTarjetaCredito;
            DeudaPrestamoBancario = deudaPrestamoBancario;
            DeudaPrestamoInformal = deudaPrestamoInformal;
            MontoSolicitado = montoSolicitado;
            PlazoDevolucion = plazoDevolucion;
        }

        public string MostrarNombreCompleto(){return NombreCompleto;}
        public int MostrarEdad(){return Edad;}
        public int MostrarDNI(){return DNI;}
        public bool MostrarTrabaja(){return Trabaja;}
        public string MostrarTipoEmpleo(){return TipoEmpleo;}
        public double MostrarIngresoMensual(){return IngresoMensual;}
        public bool MostrarTieneDeudas(){return TieneDeudas;}
        public bool MostrarDeudaTarjetaCredito(){return DeudaTarjetaCredito;}
        public bool MostrarDeudaPrestamoBancario(){return DeudaPrestamoBancario;}
        public bool MostrarDeudaPrestamoInformal(){return DeudaPrestamoInformal;}
        public double MostrarMontoSolicitado(){return MontoSolicitado;}
        public int MostrarPlazoDevolucion(){return PlazoDevolucion;}


    }
}
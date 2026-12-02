using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary1.Models
{
    public class Poliza
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public Cliente cliente { get; set; }
        public string NumeroPoliza { get; set; } = String.Empty;
        public decimal MontoAsegurado { get; set; }
        
    }
}

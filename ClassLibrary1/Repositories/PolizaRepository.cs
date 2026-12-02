using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary1.Data;
using ClassLibrary1.Models;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary1.Repositories
{
    public class PolizaRepository : GenericRepository<Poliza>
    {
        public List<Poliza> ObtenerTodasPorCliente(int idCliente)
        {
            return _context.Polizas
                .Include(p => p.cliente)
                .ToList();
        }

        public List<Poliza> ObtenerMayorMonto(int cantidad = 5)
        {
            return _context.Polizas
                .Include(p => p.cliente)
                .OrderByDescending(p => p.MontoAsegurado)
                .Take(cantidad)
                .ToList();
        }

        public int ContarPolizas()
        {
            return _context.Polizas.Count();
                
        }

        public List<Poliza> ObtenerOrdenadasPorNumero()
        {
            return _context.Polizas
                .Include(p => p.cliente)
                .OrderBy(p => p.NumeroPoliza)
                .ToList();
        }

        public bool ExistenPolizas(decimal monto)
        {
            return _context.Polizas.Any();
        }
    }
}



using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public abstract class AccesoBD
    {
        protected T EjecutarFuncion<T>(Func<BDEFEntities,T> funcion)
        {
            try
            {
                using (var context = new BDEFEntities())
                {
                    return funcion(context);
                }
            }
            catch (Exception ex)
            {
                //Retornar en formato string
                if (typeof(T)==typeof(string))
                {
                    throw new Exception($"Error:{ex.Message}");
                }
                throw new Exception("ERROR NO IDENTIFICADO");
            }
        }
        //Registro
        protected(bool validado,string mensaje) Registrar<T>(T entidad) where T : class
        {
            if (entidad == null)
            {
                return (false, $"{typeof(T)} no puede ser nulo");
            }
            return EjecutarFuncion(bd =>
            {
                bd.Set<T>().Add(entidad);
                bd.SaveChanges();
                return (true, $"{typeof(T).Name} ha sido registrado");
            });
        }
        //Modificar
        protected (bool validado,string mensaje) Modificar<T>(T entidad,int id)where T: class
        {
            if (entidad == null)
            {
                return (false, $"{typeof(T)} no puede ser nulo");
            }
            return EjecutarFuncion(bd =>
            {
                var objeto = bd.Set<T>().Find(id);
                if (objeto == null)
                {
                    return (false, $"{typeof(T)} no fue encontrado");
                }
                bd.Entry(objeto).CurrentValues.SetValues(objeto);
                bd.SaveChanges();
                return (true, $"{typeof(T)} ha sido modificado");
            });
        }
        //Eliminar fisico

        //Eliminar logico
        //Mostrar
        protected List<T> Listar<T>() where T : class
        {
            return EjecutarFuncion(bd=>
            {
                return bd.Set<T>().ToList();
            });
        }
    }
}

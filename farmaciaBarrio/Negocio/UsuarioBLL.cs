using System;
using System.Collections.Generic;
using FarmaciaBarrio.Datos;
using FarmaciaBarrio.Modelos;

namespace FarmaciaBarrio.Negocio
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _dal = new UsuarioDAL();

        public Usuario IniciarSesion(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                throw new ReglaFarmaciaException("Debe escribir usuario y clave.");

            var encontrado = _dal.ValidarLoginAsync(usuario.Trim(), clave).GetAwaiter().GetResult();
            if (encontrado == null)
                throw new ReglaFarmaciaException("Usuario o clave incorrectos.");

            return encontrado;
        }

        public string Registrar(Usuario u)
        {
            try
            {
                u.Validar();
                bool ok = _dal.InsertarAsync(u).GetAwaiter().GetResult();
                return ok ? "Usuario registrado exitosamente." : "Error: No se pudo guardar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public string Actualizar(Usuario u)
        {
            try
            {
                u.Validar();
                bool ok = _dal.ActualizarAsync(u).GetAwaiter().GetResult();
                return ok ? "Usuario actualizado exitosamente." : "Error: No se pudo actualizar.";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public string Eliminar(int idUsuario)
        {
            try
            {
                if (idUsuario <= 1)
                    return "Error: No se puede eliminar este usuario.";

                bool ok = _dal.EliminarAsync(idUsuario).GetAwaiter().GetResult();
                return ok ? "Usuario eliminado exitosamente." : "Error: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return $"Error al eliminar: {ex.Message}";
            }
        }

        public List<Usuario> ObtenerTodos() => _dal.ListarAsync().GetAwaiter().GetResult();
    }
}

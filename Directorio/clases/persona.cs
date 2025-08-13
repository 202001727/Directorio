using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Directorio.clases
{
    public class Persona
    {
        private string Nombres { get; set; } //acceder a los atributos por medio metodos get,set//
        public string Apellidos { get; set; }
        public string Direcion { get; set; }    

        public int Edad { get; set; }

        public string Telefono { get; set; }

        public string Celular { get; set; }   

        public string Email { get; set; }   

        public Persona() {
           this.Nombres = "Jose";
        }
        public string getNombres()
        {  // funcion recibi un nombre y devuelve un nombre//

            return this.Nombres;
        }
        public void setNombres(string p_nombres) {
            // funcion que  lo asigna  un valor //

            this.Nombres = p_nombres;
        }



    }
        
         
        }

    










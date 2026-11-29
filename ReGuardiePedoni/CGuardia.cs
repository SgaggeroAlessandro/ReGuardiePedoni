using System;
using System.Collections.Generic;
using System.Text;

namespace ReGuardiePedoni
{
    public class CGuardia : CPersonaggio
    {
        public CGuardia(string nome) : base(nome) { }

        public override void OnAttaccoAlRe(object sender, EventArgs e)
        {
            Comunica($"La Guardia {Nome} sta difendendo");
        }
    }
}

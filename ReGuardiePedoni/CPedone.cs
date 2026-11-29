using System;
using System.Collections.Generic;
using System.Text;

namespace ReGuardiePedoni
{
    public class CPedone : CPersonaggio
    {
        public CPedone(string nome) : base(nome) { }

        public override void OnAttaccoAlRe(object sender, EventArgs e)
        {
            Comunica($"Il Pedone {Nome} si sta preparando");
        }
    }
}

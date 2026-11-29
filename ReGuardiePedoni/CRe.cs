using System;
using System.Collections.Generic;
using System.Text;

namespace ReGuardiePedoni
{
    public class CRe : CPersonaggio
    {
        public CRe(string nome) : base(nome) { }
        public override void OnAttaccoAlRe(object sender, EventArgs e)
        {
            base.Comunica($"Il re {Nome} è sotto attacco");
        }


        public override void OnCattura(object sender, string nome)
        {
        }
    }
}

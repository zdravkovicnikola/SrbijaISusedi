using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SrbijaISusedi.Models
{
    public class Zemlja
    {
        public string Naziv { get; set; }
        public string GlavniGrad { get; set; }
        public string BrojStanovnika { get; set; }
        public string Povrsina { get; set; }
        public string Slika { get; set; } // putanja do slike
        public string Himna { get; set; } // putanja do mp3
        public string Top { get; set; } // dodatno polje za pozicioniranje prozora
        public string Left { get; set; } // dodatno polje za pozicioniranje prozora
    }
}
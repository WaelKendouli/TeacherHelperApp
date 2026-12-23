using System;
using System.Collections.Generic;
using System.Text;

namespace FileConvertionModule.Objects
{
    public class obj_Student
    {
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string DateNaissance { get; set; }
        public double? NoteActivites { get; set; }
        public double? NoteDevoir { get; set; }
        public double? NoteExamen { get; set; }
        public string Observation { get; set; }

        public obj_Student(
        string matricule,
        string nom,
        string prenom,
        string dateNaissance,
        double? noteActivites = null,
        double? noteDevoir = null,
        double? noteExamen = null,
        string observation = "")
        {
            Matricule = matricule;
            Nom = nom;
            Prenom = prenom;
            DateNaissance = dateNaissance;
            NoteActivites = noteActivites;
            NoteDevoir = noteDevoir;
            NoteExamen = noteExamen;
            Observation = observation;
        }

        public obj_Student()
        {
            

        }
    }
}
using System;

    public class Acteur
    {
    private int id;
    private string nom;
    private string prenom;
    private int anneeNaissance;

    //interface de la classe
    public Acteur(int IdActeur,string nomActeur,string prenomActeur,int anneeNaissance)
        {
            this.id = IdActeur;
            this.nom = nomActeur;
            this.prenom = prenomActeur;
            this.anneeNaissance = anneeNaissance;
        }
        public static Acteur getInstance(int idActeur,string nomActeur,string prenomActeur,int anneeNaissance)
        {
        return new Acteur(idActeur, nomActeur, prenomActeur, anneeNaissance);
        }
    }


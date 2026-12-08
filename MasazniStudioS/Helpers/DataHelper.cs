using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json;
using System.Windows;
using DataEntity;

namespace MasazniStudioS.Helpers
{
    // Společné rozhraní všech editovatelných formulářů.
    public interface IEditovatelnyFormular
    {
        bool MaNeulozeneZmeny();
        void ZahoditZmeny();
    }

    public static class DataHelper
    {
        // Společná validace pomocí Data Annotations.
        public static bool Validovat<T>(IEnumerable<T> zaznamy)
            where T : class
        {
            foreach (var zaznam in zaznamy)
            {
                var vysledky = new List<ValidationResult>();

                if (!Validator.TryValidateObject(
                    zaznam,
                    new ValidationContext(zaznam),
                    vysledky,
                    true))
                {
                    MessageBox.Show(
                        string.Join("\n",
                            vysledky.Select(v => v.ErrorMessage)),
                        "Neplatné údaje");

                    return false;
                }
            }

            return true;
        }

        // Společné ukládání libovolného typu entity.
        public static bool Ulozit<T>(
            IEnumerable<T> zaznamy,
            Func<T, int> ziskatId) where T : class
        {
            if (!Validovat(zaznamy))
            {
                return false;
            }

            try
            {
                using var db = new StudioDbContext();

                foreach (var zaznam in zaznamy)
                {
                    if (ziskatId(zaznam) == 0)
                    {
                        // Nový záznam.
                        db.Set<T>().Add(zaznam);
                    }
                    else
                    {
                        // Existující záznam.
                        var puvodni = db.Set<T>().Find(ziskatId(zaznam));

                        if (puvodni == null)
                        {
                            MessageBox.Show("Záznam již neexistuje.");
                            return false;
                        }

                        db.Entry(puvodni)
                            .CurrentValues.SetValues(zaznam);
                    }
                }

                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Chyba při ukládání");
                return false;
            }
        }

        // Společný mechanismus vrácení změn.
        public static void Vratit(Action nacistData)
        {
            if (MessageBox.Show(
                "Opravdu chcete vrátit neuložené změny?",
                "Vrácení změn",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                nacistData();
            }
        }

        // Vytvoření otisku pro porovnání původních a změněných dat.
        public static string VytvoritOtisk<T>(
            IEnumerable<T> zaznamy)
        {
            return JsonSerializer.Serialize(zaznamy);
        }
    }
}
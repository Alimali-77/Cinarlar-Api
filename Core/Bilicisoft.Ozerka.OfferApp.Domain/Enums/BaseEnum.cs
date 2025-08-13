using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public static class BaseEnum
    {
        // EnumTalepMalzemeDetayDurum
        static public string GetEnumTalepMalzemeDetayDurumName(EnumTalepMalzemeDetayDurum enumTalepMalzemeDetayDurum)
        {
            return enumTalepMalzemeDetayDurum.GetType().GetMember(enumTalepMalzemeDetayDurum.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }
        static public string GetEnumVadeName(EnumVade enumVade)
        {
            return enumVade.GetType().GetMember(enumVade.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }

        static public string GetEnumOdemeSekliName(EnumOdemeSekli enumOdemeSekli)
        {
            return enumOdemeSekli.GetType().GetMember(enumOdemeSekli.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }

        static public string GetEnumSiparisDurumName(EnumSiparisDurum enumSiparisDurum)
        {
            return enumSiparisDurum.GetType().GetMember(enumSiparisDurum.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }

        static public string GetEnumTalepDurumName(EnumTalepDurum enumTalepDurum)
        {
            return enumTalepDurum.GetType().GetMember(enumTalepDurum.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }

        static public string GetEnumMalzemeDurumName(EnumMalzemeDurum enumMalzemeDurum)
        {
            return enumMalzemeDurum.GetType().GetMember(enumMalzemeDurum.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }

        static public string GetEnumKdvName(EnumKdv enumKdv)
        {
            return enumKdv.GetType().GetMember(enumKdv.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }
        static public string GetEnumTalepDetayName(EnumTalepDetay enumTalepDetay)
        {
            return enumTalepDetay.GetType().GetMember(enumTalepDetay.ToString()).First().GetCustomAttribute<DisplayAttribute>().GetName();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Data.Models.Enums
{
    public enum Speciality
    {
        GeneralFitness = 1, // not 0 to avoid default value issues
        Yoga,
        Boxing,
        CrossFit,
    }
}

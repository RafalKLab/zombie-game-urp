using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Sklada krotka historie osoby z trzech czesci: praca, co sie stalo, charakter.
/// Zdania sa bez "he" i "she", zeby pasowaly do kazdego. Nowe dopisuj na koncu list.
/// </summary>
public static class StoryWriter
{
    private readonly struct Job
    {
        public readonly string text;
        /// <summary>Umiejetnosc i jej poziom na start, zeby historia zgadzala sie z tym, co ta osoba potrafi.</summary>
        public readonly SkillType skill;
        public readonly int level;

        public Job(string text, SkillType skill = SkillType.Building, int level = 1)
        {
            this.text = text;
            this.skill = skill;
            this.level = level;
        }

        public int Building => skill == SkillType.Building ? level : 1;
    }

    private static readonly Job[] Jobs =
    {
        new("Built houses for a living, long before anyone needed walls to survive.", SkillType.Building, 3),
        new("Ran a small carpentry shop two towns over.", SkillType.Building, 3),
        new("Repaired roofs every summer to pay for college.", SkillType.Building, 2),
        new("Fixed fences and barns on farms all over the county.", SkillType.Building, 2),
        new("Drove trucks across the country and slept in the cab.", SkillType.Exploration, 2),
        new("Taught history at a small high school."),
        new("Worked nights at a gas station off the highway."),
        new("Cooked in a roadside diner, twelve hours a day."),
        new("Delivered mail and knew every door in town.", SkillType.Exploration, 3),
        new("Sold used cars and could talk anyone into anything."),
        new("Played guitar in bars nobody remembers."),
        new("Kept the books for a company that no longer exists."),
        new("Trained dogs for the county shelter.", SkillType.Agility, 2),
        new("Cut hair on Main Street and heard every secret in town."),
        new("Hunted deer every autumn with an old rifle.", SkillType.Shooting, 3),
        new("Spent four years in the army and never liked to talk about it.", SkillType.Shooting, 2),
        new("Boxed in a gym above a laundromat.", SkillType.Fighting, 3),
        new("Worked the door at a night club and broke up fights every weekend.", SkillType.Fighting, 2),
        new("Ran marathons for fun, back when running was fun.", SkillType.Agility, 3),
        new("Guided hikers through the national park.", SkillType.Exploration, 3),
    };

    private static readonly string[] Events =
    {
        "Lost everyone in the first week and has not said much about it.",
        "Walked for eleven days straight to get out of the city.",
        "Hid in a church basement until the food ran out.",
        "Left a brother behind at a checkpoint and still thinks about it.",
        "Survived a winter alone in a cabin with a broken stove.",
        "Was on the last bus out of town. It never arrived.",
        "Buried two friends on the way here.",
        "Spent a month on a roof, waiting for help that never came.",
        "Had a group before this one. Nobody else made it.",
        "Came back for the family photos and found the house burned down.",
        "Still carries the keys to an apartment that is gone.",
        "Slept in a car for weeks, always with one eye open.",
    };

    private static readonly string[] Traits =
    {
        "Stays calm when others panic.",
        "Hates silence and hums old songs at night.",
        "Counts everything twice, even the cans.",
        "Makes bad jokes at the worst moments.",
        "Trusts people slowly, but never forgets a favor.",
        "Always sits facing the door.",
        "Gets up first and complains the least.",
        "Argues about everything, then does the work anyway.",
        "Never talks about tomorrow.",
        "Keeps a diary and lets no one read it.",
        "Cannot stand waste, not even a bent nail.",
        "Smiles rarely, but means it.",
    };

    /// <summary>Taken: historie reszty grupy, zeby nikt sie nie powtarzal. MaxBuilding: najwyzsza praca budowlana, jaka pasuje do tej osoby.</summary>
    public static string Write(IEnumerable<string> taken, int maxBuilding)
    {
        string used = string.Join(" ", taken);
        Job job = Pick(Jobs.Where(entry => entry.Building <= maxBuilding).ToArray(), entry => entry.text, used);
        return $"{job.text} {Pick(Events, entry => entry, used)} {Pick(Traits, entry => entry, used)}";
    }

    /// <summary>Co ta osoba umiala przed apokalipsa. Poziom 1 = nic szczegolnego.</summary>
    public static (SkillType skill, int level) GetStartSkill(string story)
    {
        foreach (Job job in Jobs)
            if (story.StartsWith(job.text)) return (job.skill, job.level);
        return (SkillType.Building, 1);
    }

    private static T Pick<T>(T[] options, System.Func<T, string> textOf, string used)
    {
        T[] free = options.Where(option => !used.Contains(textOf(option))).ToArray();
        if (free.Length == 0) free = options;
        return free[Random.Range(0, free.Length)];
    }
}

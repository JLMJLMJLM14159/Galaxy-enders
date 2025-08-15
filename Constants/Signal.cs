using MessagePack;
using static Galaxy_enders.Constants.Signal.Verbs;

namespace Galaxy_enders.Constants
{
    [MessagePackObject(keyAsPropertyName: true)]
    public class Signal
    {
        public readonly Verbs Verb;
        public readonly Nouns Noun;
        public enum Verbs
        {
            loot,
            openmenu,
            spawn,
            despawn,
            kill,
            changelevel
        }
        public enum Nouns
        {
            [Lootable]
            terminal,
            [Landscape]
            decompression_chamber,
            [Menu]
            vending_machine,
            [Mob]
            boss,
            [Menu]
            merchant
        }

        public Signal(Verbs verb, Nouns noun, bool executeImmediately)
        {
            Attribute[] attributes = [.. typeof(Nouns).GetMember(noun.ToString())[0].GetCustomAttributes(false).Cast<Attribute>()];

            bool canYouVerbNoun = false;
            foreach (Attribute attr in attributes)
            { if (LinkNounAttrToVerb(attr).Contains(Verb)) { canYouVerbNoun = true; } }
            if (!canYouVerbNoun) { return; }

            Verb = verb;
            Noun = noun;

            if (executeImmediately) { Execute(); }
        }

        public Signal() { }

        public static Verbs[] LinkNounAttrToVerb(Attribute attr)
        {
            if (attr is LootableAttribute) { return [loot]; }
            if (attr is MobAttribute) { return [spawn, despawn, kill]; }
            if (attr is MenuAttribute) { return [openmenu]; }
            if (attr is LandscapeAttribute) { return [changelevel]; }
            return [];
        }

        public void Execute()
        {
            Attribute[] attributes = [.. typeof(Nouns).GetMember(Noun.ToString())[0].GetCustomAttributes(false).Cast<Attribute>()];

            bool canYouVerbNoun = false;
            foreach (Attribute attr in attributes)
            { if (LinkNounAttrToVerb(attr).Contains(Verb)) { canYouVerbNoun = true; } }
            if (!canYouVerbNoun) { return; }

            // ACTUALLY DO THE THING
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class LootableAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class MobAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class MenuAttribute : Attribute
    { }

    [AttributeUsage(AttributeTargets.Field)]
    public class LandscapeAttribute : Attribute
    { }
}
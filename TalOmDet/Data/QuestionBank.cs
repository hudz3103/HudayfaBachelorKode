
using TalOmDet.Models;

namespace TalOmDet.Data;

public static class QuestionBank
{
    // ========================================
    // X1 - HELIKOPTEREN
    // ========================================

    public static readonly Theme[] HelicopterThemes =
    [
        new(
            "Frihed",
            "Længsel, grænser og selvbestemmelse",
            [
                "Hvad betyder det for dig at føle dig fri?",

                "Kan man føle sig fri, selvom man er fysisk begrænset?",

                "Hvad kan forhindre et menneske i at være sig selv?",

                "Hvordan kan andres forventninger begrænse vores frihed?",

                "Hvad tror du, frihed kunne betyde for Ovartaci?"
            ]
        ),

        new(
            "Drømme",
            "Håb, fantasi og forestillinger",
            [
                "Hvilken betydning har drømme for vores mentale velbefindende?",

                "Hvordan kan fantasien hjælpe os, når livet bliver svært?",

                "Hvorfor tror du, mennesker drømmer om at flygte fra hverdagen?",

                "Kan en drøm have værdi, selvom den aldrig bliver til virkelighed?",

                "Hvad kan helikopteren fortælle os om betydningen af håb?"
            ]
        ),

        new(
            "Adfærd og normalitet",
            "Fordomme, normer og menneskelig forskellighed",
            [
                "Hvem bestemmer, hvad der er normal adfærd?",

                "Hvorfor har vi nogle gange svært ved at acceptere mennesker, der tænker anderledes?",

                "Hvornår bliver noget betragtet som kreativt frem for mærkeligt?",

                "Hvordan kan vores fordomme påvirke måden, vi møder andre mennesker på?",

                "Ville du betragte helikopteren anderledes, hvis du ikke kendte kunstnerens baggrund?"
            ]
        )
    ];

    public static readonly string[] HelicopterShared =
    [
        "Hvad fortæller helikopteren jer om menneskets behov for frihed?",

        "Har jeres samtale ændret måden, I ser værket på?",

        "Hvad ser I i helikopteren ud over selve konstruktionen?"
    ];

    // ========================================
    // X2 - OVARTACIS VÆRELSE
    // ========================================

    public static readonly Theme[] RoomThemes =
    [
        new(
            "Identitet",
            "Mennesket bag de betegnelser, vi får",
            [
                "Hvad kan et menneskes værelse fortælle om, hvem personen er?",

                "Hvad risikerer vi at overse, når vi først og fremmest ser et menneske som patient?",

                "Hvordan påvirker andres opfattelse af os vores egen identitet?",

                "Hvad betyder det at blive set og anerkendt for den, man er?",

                "Hvordan kan kunst og personlige genstande være en måde at udtrykke sin identitet på?"
            ]
        ),

        new(
            "Tryghed og sårbarhed",
            "Personlige rum, omsorg og mental sundhed",
            [
                "Hvad gør et sted trygt for et menneske?",

                "Hvorfor kan det være svært at vise sin sårbarhed over for andre?",

                "Hvilken betydning har vores omgivelser for, hvordan vi har det mentalt?",

                "Hvordan kan vi gøre det lettere for andre at fortælle, når de har det svært?",

                "Hvad betyder det at have et sted, hvor man kan være sig selv uden at blive dømt?"
            ]
        ),

        new(
            "Ensomhed og fællesskab",
            "Relationer, isolation og tilhørsforhold",
            [
                "Kan man føle sig ensom, selvom man er omgivet af andre mennesker?",

                "Hvad får et menneske til at føle sig som en del af et fællesskab?",

                "Hvordan kan psykisk sårbarhed påvirke ens oplevelse af at høre til?",

                "Hvilken betydning kan små handlinger have for et menneske, der føler sig udenfor?",

                "Hvad kan vi gøre for at skabe fællesskaber med plads til forskellighed?"
            ]
        )
    ];

    public static readonly string[] RoomShared =
    [
        "Hvad fortæller værelset jer om Ovartaci som menneske?",

        "Er der noget ved værelset, som I kan genkende fra jeres eget liv?",

        "Hvordan påvirker mødet med værelset jeres opfattelse af mennesker i psykiatrien?"
    ];

    // ========================================
    // X3 - MALERIET
    // ========================================

    public static readonly Theme[] PaintingThemes =
    [
        new(
            "Følelser og indre verdener",
            "Tanker og følelser, der kan være svære at sætte ord på",
            [
                "Hvilke følelser vækker maleriet i dig?",

                "Hvorfor kan nogle følelser være lettere at udtrykke gennem kunst end gennem ord?",

                "Kan kunst hjælpe os med at forstå følelser, vi ikke selv har oplevet?",

                "Hvorfor kan det være svært at fortælle andre, hvordan man egentlig har det?",

                "Hvordan ville du udtrykke en følelse, hvis du ikke måtte bruge ord?"
            ]
        ),

        new(
            "Perspektiver og forskellighed",
            "Forskellige måder at forstå og opleve verden på",
            [
                "Hvorfor kan to mennesker opleve det samme kunstværk forskelligt?",

                "Hvad kan vi lære af mennesker, der oplever verden anderledes end os selv?",

                "Hvorfor kan det være svært at forstå noget, man ikke selv har oplevet?",

                "Hvordan kan vi møde andres oplevelser uden straks at bedømme dem?",

                "Behøver vi at forstå et andet menneskes oplevelse for at respektere den?"
            ]
        ),

        new(
            "Fordomme og accept",
            "At se mennesket frem for diagnosen",
            [
                "Påvirker kendskabet til en kunstners psykiske sygdom måden, vi vurderer kunsten på?",

                "Hvorfor er psykisk sygdom stadig et svært samtaleemne for mange?",

                "Hvordan kan sproget, vi bruger om psykisk sygdom, påvirke vores syn på andre?",

                "Hvad betyder det at acceptere et menneske, som er anderledes end en selv?",

                "Hvordan kan kunsten være med til at udfordre fordomme om psykisk sygdom?"
            ]
        )
    ];

    public static readonly string[] PaintingShared =
    [
        "Hvilke forskelle er der mellem jeres fortolkninger af maleriet?",

        "Har samtalen givet jer et nyt perspektiv på værket?",

        "Hvad kan maleriet lære os om at møde andre menneskers oplevelser med åbenhed?"
    ];
}

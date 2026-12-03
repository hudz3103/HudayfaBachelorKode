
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
    // X3 - HÅNDENS ARBEJDE
    // ========================================

    public static readonly Theme[] HandcraftThemes =
    [
        new(
            "Kreativitet og selvudtryk",
            "At udtrykke tanker og følelser uden ord",
            [
                "Hvorfor kan det nogle gange være lettere at udtrykke sig gennem kreative aktiviteter end gennem ord?",

                "Hvilken betydning kan kreativitet have, når man har svært ved at sætte ord på sine følelser?",

                "Hvad kan et håndlavet kunstværk fortælle om mennesket bag?",

                "Er der en kreativ aktivitet, hvor du føler, at du kan være dig selv?",

                "Behøver man at forstå et kunstværk for at værdsætte det, som kunstneren udtrykker?"
            ]
        ),

        new(
            "Fordybelse og velbefindende",
            "Ro, meningsfulde aktiviteter og mental sundhed",
            [
                "Hvad betyder det for dig at have noget meningsfuldt at beskæftige dig med?",

                "Hvordan kan det at fordybe sig i en aktivitet påvirke vores mentale velbefindende?",

                "Hvilken betydning kan det have at skabe noget med sine egne hænder?",

                "Hvilke aktiviteter kan give dig en pause fra hverdagens bekymringer?",

                "Hvilken betydning tror du, håndarbejde kunne have for mennesker, der var indlagt i længere tid?"
            ]
        ),

        new(
            "Evner og anerkendelse",
            "At se menneskets muligheder frem for dets begrænsninger",
            [
                "Hvad lægger du mærke til ved de evner og den tålmodighed, der ligger bag dette værk?",

                "Hvorfor er det vigtigt at anerkende menneskers evner frem for kun at fokusere på deres udfordringer?",

                "Hvordan kan det at skabe noget påvirke et menneskes selvopfattelse?",

                "Påvirker kendskabet til en kunstners psykiske udfordringer måden, vi vurderer personens kunst på?",

                "Hvordan kan vi skabe mere plads til, at mennesker med psykiske udfordringer kan udfolde deres evner?"
            ]
        )
    ];

    public static readonly string[] HandcraftShared =
    [
        "Hvad kan dette værk fortælle jer om menneskers evner, kreativitet og muligheder, uanset deres psykiske udfordringer?",

        "Hvordan kan kreative aktiviteter give mennesker mulighed for at udtrykke sig og finde mening i hverdagen?",

        "Har jeres samtale ændret, hvad I lægger mærke til ved værket eller mennesket bag det?"
    ];
}

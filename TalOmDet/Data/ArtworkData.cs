
using TalOmDet.Models;

namespace TalOmDet.Data;

public static class ArtworkData
{
    public static readonly Artwork[] Works =
    [
        new(
            1,
            "Helikopteren",
            "TALOMDET-01",
            "/images/artwork-1.webp",
            "Betragt helikopteren og reflekter over menneskets længsel efter frihed.",
            QuestionBank.HelicopterThemes,
            QuestionBank.HelicopterShared
        ),

        new(
            2,
            "Ovartacis værelse",
            "TALOMDET-02",
            "/images/artwork-2.webp",
            "Tag et øjeblik til at betragte værelset og de genstande, der omgiver jer.",
            QuestionBank.RoomThemes,
            QuestionBank.RoomShared
        ),

        new(
            3,
            "Maleriet",
            "TALOMDET-03",
            "/images/artwork-3.webp",
            "Betragt maleriets farver, former og detaljer. Læg mærke til, hvilke tanker og følelser det vækker.",
            QuestionBank.PaintingThemes,
            QuestionBank.PaintingShared
        )
    ];
}

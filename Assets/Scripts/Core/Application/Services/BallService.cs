using System;

public class BallService
{
    private readonly GameService gameService;
    private readonly Func<ColorType>   getBottomArcColor; 

    private static readonly ColorType[] AllColors = (ColorType[])Enum.GetValues(typeof(ColorType));

    public BallService(GameService gameService, Func<ColorType> getBottomArcColor)
    {
        this.gameService       = gameService;
        this.getBottomArcColor = getBottomArcColor;
    }

    public void HandleBounce(ColorType ballColor)
    {
        ColorType bottomColor = getBottomArcColor();

        if (ballColor == bottomColor)
            gameService.AddScore(1);
        else
            gameService.GameOver();
    }

    public void HandleBallMissed()
    {
        gameService.GameOver();
    }

    public ColorType GetNextColor(ColorType currentColor)
    {
        if (AllColors.Length <= 1) return currentColor;

        ColorType next;
        do
        {
            next = AllColors[UnityEngine.Random.Range(0, AllColors.Length)];
        }
        while (next == currentColor);

        return next;
    }

    public ColorType GetRandomColor()
    {
        return AllColors[UnityEngine.Random.Range(0, AllColors.Length)];
    }
}
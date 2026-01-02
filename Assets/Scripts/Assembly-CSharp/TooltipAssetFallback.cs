using UnityEngine;

/// <summary>
/// Fallback handler for Tooltip asset loading errors.
/// This class provides default tooltip data when the main Tooltip.asset fails to load.
/// </summary>
public static class TooltipAssetFallback
{
    private static TooltipMaster _fallbackTooltips;
    
    public static TooltipMaster GetFallbackTooltips()
    {
        if (_fallbackTooltips == null)
        {
            _fallbackTooltips = ScriptableObject.CreateInstance<TooltipMaster>();
            
            // Add some basic fallback tooltips
            _fallbackTooltips.param.Add(new TooltipMaster.Param
            {
                Id = "Amechan_game",
                Speaker = "",
                Summary = "",
                BodyJp = "ゲームの説明",
                BodyEn = "Game description",
                BodyCn = "游戏说明",
                BodyKo = "게임 설명",
                BodyTw = "遊戲說明",
                BodyVn = "Mô tả trò chơi",
                BodyFr = "Description du jeu",
                BodyIt = "Descrizione del gioco",
                BodyGe = "Spielbeschreibung",
                BodySp = "Descripción del juego",
                BodyRu = "Описание игры"
            });
            
            Debug.Log("Created fallback tooltip data");
        }
        
        return _fallbackTooltips;
    }
}

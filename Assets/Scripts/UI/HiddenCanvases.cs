using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Chowa na czas scenki paski, napisy i podpowiedzi gry, a potem je oddaje.</summary>
public class HiddenCanvases
{
    private readonly List<Canvas> hidden = new();

    /// <summary>Tylko z tej sceny. Except zostaje widoczny.</summary>
    public void Hide(Transform except = null)
    {
        hidden.Clear();
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!canvas.enabled || canvas.gameObject.scene != SceneManager.GetActiveScene()) continue;
            if (except != null && canvas.transform.IsChildOf(except)) continue;

            canvas.enabled = false;
            hidden.Add(canvas);
        }
    }

    public void Show()
    {
        foreach (Canvas canvas in hidden)
            if (canvas != null) canvas.enabled = true;
        hidden.Clear();
    }

    /// <summary>Tych rzeczy za chwile juz nie bedzie.</summary>
    public void Forget() => hidden.Clear();
}

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;


    // Add member variables to store references to all of the UI text.
    [SerializeField] private TMP_Text _uiPointsC;
    [SerializeField] private TMP_Text _uiPointsU;
    [SerializeField] private TMP_Text _uiPointsR;

    [SerializeField] private TMP_Text _uiPointsCFin;
    [SerializeField] private TMP_Text _uiPointsUFin;
    [SerializeField] private TMP_Text _uiPointsRFin;

    [SerializeField] private TMP_Text _uiPointsGrandTotal;

    [SerializeField] private TMP_Text _TimerUi;

    [SerializeField] private AudioClip loop;
    
    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
        
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            
            // Update the game timer text.
            
             _TimerUi.SetText("Time Left: "+_timeRemaining.ToShortString(5));
            if (_timeRemaining <= 0)
            {
                EndGame();
                
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;
        
        // Update the game timer text.
        
            _TimerUi.SetText("Time Left: "+_timeRemaining.ToShortString(5));
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);
        
        // Update the final score text in the game over UI.
        if (_commonPoints<10)
        {
            _uiPointsCFin.SetText("0"+_commonPoints.ToString()+" common");
        }
        else
        {
            _uiPointsCFin.SetText(_commonPoints.ToString()+" common");
        }
        if (_uncommonPoints<10)
        {
            _uiPointsUFin.SetText("0"+_uncommonPoints.ToString()+" uncommon");
        }
        else
        {
            _uiPointsUFin.SetText(_uncommonPoints.ToString()+" uncommon");
        }
        if (_rarePoints<10)
        {
            _uiPointsRFin.SetText("0"+_rarePoints.ToString()+" rare");
        }
        else
        {
            _uiPointsRFin.SetText(_rarePoints.ToString()+" rare");
        }
        if ((_commonPoints+_uncommonPoints*2+_rarePoints*3)<10)
        {
            _uiPointsGrandTotal.SetText("Final Score: 0"+(_commonPoints+_uncommonPoints*2+_rarePoints*3).ToString());
        }
        else
        {
            _uiPointsGrandTotal.SetText("Final Score: "+(_commonPoints+_uncommonPoints*2+_rarePoints*3).ToString());
        }
        
        
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem (Rarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch(rarity)
        {
           case Rarity.common: _commonPoints+=1;  break;
           case Rarity.uncommon: _uncommonPoints+=1;  break;
           case Rarity.rare: _rarePoints+=1;  break;

        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (Rarity rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch(rarity)
        {
           case Rarity.common: _commonPoints-=1;  break;
           case Rarity.uncommon: _uncommonPoints-=1;  break;
           case Rarity.rare: _rarePoints-=1;  break;

        }
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        // Update your points text.
        _uiPointsC.SetText("C: "+_commonPoints.ToString());
        _uiPointsU.SetText("U: "+_uncommonPoints.ToString());
        _uiPointsR.SetText("R: "+_rarePoints.ToString());
        
        
        
           
        
         
         
    }
}
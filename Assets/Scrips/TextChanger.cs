using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class TextChanger : MonoBehaviour
{
	public TextMeshProUGUI statusText; 
    
public BlockPickup playerPickupScript;

   
	    private bool level1SequenceStarted = false;
   
      void Update() 
    {
        if (statusText != null && playerPickupScript != null) 
        {
            string currentScene = SceneManager.GetActiveScene().name;


			 if (currentScene == "Level1" && !level1SequenceStarted)
			 {
				 StartCoroutine(Level1Sequence());
			 }

		 if (currentScene == "Level1.5") 
            {
             
                    statusText.text = "Watch out the green sludge will damage you. You have 3 hearts";
              
            }

            if (currentScene == "Level2") 
            {
             
                if (playerPickupScript.hasAbility) 
                {
                    statusText.text = "While next to block press E to Lift the it above the player and freeze it for 5 seconds";
                } 
                else 
                {
                    statusText.text = "Grab the ability";
                }
            }
			
			if (currentScene == "Level3") 
            {
             
                if (playerPickupScript.hasAbility2) 
                {
                    statusText.text = "Click to fire freeze that will last 3 seconds";
                } 
                else 
                {
                    statusText.text = "Grab the ability";
                }
            }
			
			if (currentScene == "Level4") 
            {
             
                if (playerPickupScript.hasAbility3) 
                {
                    statusText.text = "Wall Slide and Wall jump 1 second cooldown";
                } 
                else 
                {
                    statusText.text = "Grab the ability";
                }
            }
			if (currentScene == "Level5") 
            {
             
                if (playerPickupScript.hasAbility4) 
                {
                    statusText.text = "Enemy freeze will lift the enemy above the players head and turn them into a brief platform";
                } 
                else 
                {
                    statusText.text = "some floors are discolored because the disappear after a little";
                }
            }
        }
    }
	IEnumerator Level1Sequence() 
    {
        level1SequenceStarted = true;
        statusText.text = "Get to the brown door and press F to move to the next level. Use the arrows to move and space to jump.";
        
        yield return new WaitForSeconds(10f);
        
        statusText.text = "*Hint* The grey block is moveable.";
    }
	
	

}
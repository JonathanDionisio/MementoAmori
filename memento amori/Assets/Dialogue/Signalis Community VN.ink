//This File is For the Central Run That Stems out to Other Runs
//Encrer Currently doesnt seem to run side branches 

INCLUDE globals.ink

//This is the Collection of Variables Stored For runs
VAR adlerLove = 0
VAR euleLove = 0
VAR correctColor = 0
VAR playerColor = 0

//This is External Encrer Library Functions
EXTERNAL background(string)

EXTERNAL showColorGame()
EXTERNAL hideColorGame()
EXTERNAL getPlayerColorChoice()
EXTERNAL resetColorGame()

//This is start line
->Leng

//This is Internal Encrer Library Functions
=== function maybe(list, chance)
    ~ return RANDOM(1, chance) == 1

=== function setCorrectColor()
    ~ correctColor = RANDOM(1, 6)
    // 1=Green, 2=Blue, 3=Red, 4=Yellow, 5=Pink, 6=Black

=== function getColorName(colorNum)
    {
    - colorNum == 1: Green
    - colorNum == 2: Blue
    - colorNum == 3: Red
    - colorNum == 4: Yellow
    - colorNum == 5: Pink
    - else: Black
    }

==Leng==
#bgm: play
~background("matsuribg_0")
What's taking her so long? #speaker: Joel
She was never late like this from our previous dates
#portrait_anim: talking (Carlo)-Sheet_0, talking (Carlo)-Sheet_1, talking (Carlo)-Sheet_2
Joel! #speaker: Clementine
Sorry I'm late
I got few errands I had to do before going here
No problem, you look very beautiful! #speaker: Joel
Thanks! #speaker: Clementine
I hope you're fine with our date in this fair #speaker: Joel
I usually go here for fun
Yeah, Im fine with this #speaker: Clementine
I think I used to go here with someone else
Ex lover? #speaker: Joel
I don't know, someone close, maybe like a family? #speaker: Clementine
Forget it, Let's just enjoy our date tonight!
Ohh okay #speaker: Joel
Shall we start enjoying this date? #speaker: Clementine
Where should we start?

//Eat or play
*How about we eat first #speaker: Joel
Great Idea, I'm so hungry right now #speaker: Clementine
We also need enough energy to play and other things later
-> Eat

*How about we play first? #speaker: Joel
Ehhh? #speaker: Clementine
I just got here and I don't have enough energy
Well if that's what you want
Let's try that color game over there #speaker: Joel
-> ColorGame

//Color game play
=== ColorGame ===
#speaker: operator
~ setCorrectColor()
~ showColorGame()
Pick a color! Current pesos: {pesos} #speaker: operator
+ [Continue] -> CheckColor

=== CheckColor ===
#speaker: operator
~ hideColorGame()
~ playerColor = getPlayerColorChoice()
The color you picked is: {getColorName(playerColor)}
The winning color is: {getColorName(correctColor)}
{playerColor == correctColor:
    -> WinGame
- else:
    -> LoseResult
}

=== WinGame ===
Congratulations! #speaker: operator
You Won!
Your reward is a stuff toy
Woah Well played Joel! #speaker: Clementine
And thanks for this stuff toy
I'll make sure to take care of it
-> AfterGame

=== LoseResult ===
Money got deducted 10 Pesos
~ pesos -= 10
-> PlayAgainChoice

=== PlayAgainChoice ===
Play again? #speaker: operator
+ [Yes]
    {pesos > 0:
        -> ColorGameRestart
    - else:
        -> GameOver
    }
+ [No]
    -> AfterGame

=== ColorGameRestart ===
~ resetColorGame()
~ setCorrectColor()
~ showColorGame()
Pick a color! Current pesos: {pesos} #speaker: operator
+ [Continue] -> CheckColor

=== GameOver ===
You have no more money to play #speaker: operator
Better luck next time
Deng that was a bad game #speaker: Clementine
That's alright
Better luck next time I guess
-> AfterGame

=== AfterGame ===
~ hideColorGame()
Well that was a fun game #speaker: Joel
Yeah that was actually fun #speaker: Clementine
Let's get going now cause I really I'm really hungry right now
-> END

//eat 
=== Eat ===
Thank you for choosing to eat right #speaker: Clementine
For sure #speaker: Joel
-> END

#sfx: fireworks
-

->END

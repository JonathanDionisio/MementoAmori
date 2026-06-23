//This File is For the Central Run That Stems out to Other Runs
//Encrer Currently doesnt seem to run side branches 

INCLUDE globals.ink

//This is the Collection of Variables Stored For runs
VAR adlerLove = 0
VAR euleLove = 0
VAR correctColor = 0
VAR playerColor = 0
VAR correctFood = 0
VAR playerFood = 0
VAR foodRound = 0
VAR foodsCorrect = 0
VAR foodOption1 = 0
VAR foodOption2 = 0
VAR food1 = 0
VAR food2 = 0
VAR food3 = 0
VAR food4 = 0
VAR food5 = 0
VAR food6 = 0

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

=== function setCorrectFood()
    ~ correctFood = RANDOM(1, 6)
    // 1=Loco Empanada, 2=Fishball, 3=Cotton Candy, 4=Palomig, 5=Ice Cream, 6=Corndog

=== function getFoodName(foodNum)
    {
    - foodNum == 1: Kwek-Kwek
    - foodNum == 2: Fishball
    - foodNum == 3: Cotton Candy
    - foodNum == 4: Palamig
    - foodNum == 5: Ice Cream
    - foodNum == 6: Corndog
    - foodNum == 7: Siomai
    - foodNum == 8: Siopao
    - foodNum == 9: Isaw
    - foodNum == 10: Banana Cue
    - else: Ilocos Empanada
    }

=== function getRandomFood()
    ~ return RANDOM(1, 11)

=== function getFoodOption()
    ~ return RANDOM(1, 11)

==Leng==
#bgm: play
~background("matsuribg_0")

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
-> AfterGandE

//eatminigame 
=== Eat ===
So what food should we try first? #speaker: Joel

I honestly don't know, there's a lot to choose #speaker: Clementine

Choose anything you want, I got you #speaker: Joel

Okay, but I hope you can memorize it #speaker: Clementine
and I want to try it in order 

Okay, Let's hear it #speaker: Joel

//Clementine will tell joel the food she want in order, the order needs to be random so it can be challengine
//Joel or the player must able to pick the right food order to win, the number of foods will be 6
I'm thinking of 6 foods in random order #speaker: Clementine
You gotta pick them in the exact order I say!
You got 3 seconds per food, ready?

~ food1 = RANDOM(1, 11)
~ food2 = RANDOM(1, 11)
~ food3 = RANDOM(1, 11)
~ food4 = RANDOM(1, 11)
~ food5 = RANDOM(1, 11)
~ food6 = RANDOM(1, 11)

Here's the first: {getFoodName(food1)} #speaker: Clementine

And second: {getFoodName(food2)} #speaker: Clementine

Third: {getFoodName(food3)} #speaker: Clementine

Fourth: {getFoodName(food4)} #speaker: Clementine

Fifth: {getFoodName(food5)} #speaker: Clementine

And last: {getFoodName(food6)} #speaker: Clementine

That's the order! Now let's see if you can pick them correctly!

-> EatGameStart

=== EatGameStart ===
~ foodRound = 0
~ foodsCorrect = 0
Let's begin! Ready to start? #speaker: Clementine
Here we go!
    -> Round1

=== Round1 ===
~ foodRound = 1
~ correctFood = food1
~ foodOption1 = RANDOM(1, 11)
{foodOption1 == correctFood: 
    ~ foodOption1 = RANDOM(1, 11)
}
First food - which one? #speaker: Clementine
* [{getFoodName(correctFood)}]
    ~ foodsCorrect += 1
    Yes! Let's keep going! #speaker: Clementine
    -> Round2
* [{getFoodName(foodOption1)}]
    Nope, it was {getFoodName(correctFood)}! Next one! #speaker: Clementine
    -> Round2

=== Round2 ===
~ foodRound = 2
~ correctFood = food2
~ foodOption1 = RANDOM(1, 11)
{foodOption1 == correctFood: 
    ~ foodOption1 = RANDOM(1, 11)
}
Second food? #speaker: Clementine
* [{getFoodName(correctFood)}]
    ~ foodsCorrect += 1
    Correct! Next! #speaker: Clementine
    -> Round3
* [{getFoodName(foodOption1)}]
    Wrong, it was {getFoodName(correctFood)}! Moving on! #speaker: Clementine
    -> Round3

=== Round3 ===
~ foodRound = 3
~ correctFood = food3
~ foodOption1 = RANDOM(1, 11)
{foodOption1 == correctFood: 
    ~ foodOption1 = RANDOM(1, 11)
}
Third one? #speaker: Clementine
* [{getFoodName(correctFood)}]
    ~ foodsCorrect += 1
    Right! Onwards! #speaker: Clementine
    -> Round4
* [{getFoodName(foodOption1)}]
    No, it was {getFoodName(correctFood)}! Next! #speaker: Clementine
    -> Round4

=== Round4 ===
~ foodRound = 4
~ correctFood = food4
~ foodOption1 = RANDOM(1, 11)
{foodOption1 == correctFood: 
    ~ foodOption1 = RANDOM(1, 11)
}
Fourth? #speaker: Clementine
* [{getFoodName(correctFood)}]
    ~ foodsCorrect += 1
    Yes! Almost there! #speaker: Clementine
    -> Round5
* [{getFoodName(foodOption1)}]
    Wrong, it was {getFoodName(correctFood)}! Keep going! #speaker: Clementine
    -> Round5

=== Round5 ===
~ foodRound = 5
~ correctFood = food5
~ foodOption1 = RANDOM(1, 11)
{foodOption1 == correctFood: 
    ~ foodOption1 = RANDOM(1, 11)
}
Fifth one? #speaker: Clementine
* [{getFoodName(correctFood)}]
    ~ foodsCorrect += 1
    Perfect! Last one! #speaker: Clementine
    -> Round6
* [{getFoodName(foodOption1)}]
    Nope, {getFoodName(correctFood)}! Final one! #speaker: Clementine
    -> Round6

=== Round6 ===
~ foodRound = 6
~ correctFood = food6
~ foodOption1 = RANDOM(1, 11)
{foodOption1 == correctFood: 
    ~ foodOption1 = RANDOM(1, 11)
}
Last one? #speaker: Clementine
* [{getFoodName(correctFood)}]
    ~ foodsCorrect += 1
    Great! Done! #speaker: Clementine
    -> EatResults
* [{getFoodName(foodOption1)}]
    No, it was {getFoodName(correctFood)}! All done! #speaker: Clementine
    -> EatResults

=== EatResults ===
{foodsCorrect == 6:
    Perfect! All 6 correct! #speaker: Clementine
    Amazing Joel!
- else:
    You got {foodsCorrect} out of 6 #speaker: Clementine
    Not bad!
}
-> AfterEating

=== AfterEating ===
Those foods were so delicious and very flavorful #speaker: Clementine
Thank you Joel
I'm satisfied!
-> AfterGandE

=== AfterGandE === 
What? #speaker: Clementine

What? #speaker: Joel?

Did you got into an accident or something? #speaker: Clementine

Ohh yeah I think so and I just can't remember it #speaker: Joel

I also got into a serious accident, I was driving very late at night #speaker: Clementine

Yeah, thank god you're alive because I'm having fun with you right now #speaker: Joel

Me too Joel #speaker: Clementine 

//fireworks 

My wife... #speaker: Joel

What? #speaker: Clementine

i remember that I got into an accident with my ex wife #speaker: Joel
And she did not make it

Ohh #speaker: Clementine
i'm very sorry 

It wwas my fault #speaker: Joel
I was driving and I was very drunk because we fought that night

We all go through something even if you think its your fault #speaker: Clementine
We don't deserve to suffer forever

Thanks Clem #speaker: Joel
I really appreciated the comforting words clemy

Clemy #speaker: Clementine

Clemy, I think it's cute #speaker: Joel

Did the accident happen on long island road ? #speaker: Clementine

Yes...How did you know? #speaker: Joel

// Clem is crying

Ohh joel, why does the world made us meet again #speaker: Clementine

ohh... #speaker: Joel
No
This can't be real
You're my
And you're alive

I guess we both wanted to erase each other in our memories #Clementine
Except you wanted me to be remembered to be dead

I'm sorry #speaker: Joel
I don't remember why I remember you...
dead 

I guess we broke up some time after the accident #speaker: Clementine

Yeah... #speaker: Joel

...
...
...

I think I'm going home now #speaker; Clementine

Wait #speaker: Joel

What? #speaker: Clementine
You wanna recreate every messed up thing we've been through together?
We both know how this will end up
I don't know what i'm gonna do with this memories right now\


*I know #speaker: Joel
But I know that I would love to remember and experience every messed up things again with you 

//The End


*Let's forget each other again #speaker: Joel
What ever I did when we were together
I think it would be better for us if we forget each other again 

... #speaker: Clementine
What are we gonna do if we meet again after we erase each other from our memories

I guess that's up us after the erasure #speaker: Joel

I think I wanna stay for a little longer #speaker: Clementine
And enjoy our last time moment right now
...
I wish you'd stayed before  

I wish I'd stayed too #speaker: Joel
I wish I'd done a lot of things 
I wish...
I wish I'd stayed, I do.

What if you stayed this time and make up a goodbye atleast #speaker: Clementine

I will stay this time #speaker: Joel

// Clem smiled at joel then the camera slowly fades next with the sound of the fireworks and people

// The End




#sfx: fireworks
-

->END



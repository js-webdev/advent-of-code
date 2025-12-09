using System;

namespace AdventOfCode2025.Services;

public class Safe(bool countAllZeros = false)
{
  private int currentState = 50;
  private int zeroStateCount = 0;
  private readonly bool countAllZeros = countAllZeros;

  public void Turn(string directionSteps)
  {
    char direction = directionSteps[0];
    int stepCount = int.Parse(directionSteps[1..]);
    int startPosition = this.currentState;

    if (direction == 'R')
    {
      this.currentState = (this.currentState + stepCount) % 100;
      if (this.countAllZeros)
      {
        this.zeroStateCount += (startPosition + stepCount) / 100;
      }
    }
    else
    {
      this.currentState = ((this.currentState - stepCount) % 100 + 100) % 100;
      if (this.countAllZeros)
      {
        if (stepCount >= startPosition && startPosition > 0)
        {
          this.zeroStateCount += 1 + (stepCount - startPosition) / 100;
        }
        else if (startPosition == 0)
        {
          this.zeroStateCount += stepCount / 100;
        }
      }
    }

    if (!this.countAllZeros && this.currentState == 0)
    {
      this.zeroStateCount++;
    }
  }

  public int GetCurrentState()
  {
    return this.currentState;
  }

  public int GetZeroStateCount()
  {
    return this.zeroStateCount;
  }
}

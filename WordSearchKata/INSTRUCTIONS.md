# Word Search Kata

## Kata Description

Given a 2D grid of characters and a word, determine whether the word exists in the grid.

The word can be constructed from letters of sequentially adjacent cells, where adjacent cells are horizontally or vertically neighboring.

Each cell may only be used once per word.

## Movement Rules

- You may start from any cell in the grid.
- Allowed movements: Up, Down, Left, Right.
- Diagonal movement is not allowed.
- A cell cannot be reused within the same word path.

## The Task

Write a method with the following signature:

```csharp
public static bool Exists(char[][] board, string word)
```

Return `true` if the word exists in the grid, otherwise return `false`.

## Solution Strategy

Consider using a **backtracking** approach:

1. For each cell in the board, try it as a starting point
2. Use depth-first search (DFS) to explore adjacent cells
3. Mark visited cells to prevent reusing them in the same path
4. Unmark cells when backtracking to explore other paths
5. Return true if the complete word is found

## Test Cases

The following test cases are provided:

### BasicTests
- Board: 4x3 grid with mixed characters
- "ABCCED" should return true
- "SEE" should return true
- "ABCB" should return false

### SingleCellGrid
- Single cell 'A'
- "A" should return true
- "B" should return false

### WordLongerThanGrid
- 2x2 grid with A,B,C,D
- "ABCDE" should return false (word is longer than available cells)

### MultipleStartingPoints
- 3x4 grid of all 'A's
- "AAAA" should return true (can be found starting from any cell)

### PathCannotReuseCell
- 2x2 grid with A,B,C,D
- "ABA" should return false (cannot reuse cell 'A')

## How to Run Tests

1. Build the project
2. Open Test Explorer in Visual Studio
3. Run all tests or run specific test methods
4. Implement the `Exists` method in the `WordSearch` class to make the tests pass

## Tips

- Start by checking edge cases (empty board, single character word, etc.)
- Use a helper method for DFS to keep your code clean
- Track visited cells using a 2D boolean array or modify the board temporarily
- Remember to restore the board state when backtracking

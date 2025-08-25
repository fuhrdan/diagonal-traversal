//*****************************************************************************
//** 498. Diagonal Traverse                                         leetcode **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
int* findDiagonalOrder(int** mat, int matSize, int* matColSize, int* returnSize) {
    int m = matSize;
    int n = matColSize[0];
    int total = m * n;
    int* result = (int*)malloc(sizeof(int) * total);

    *returnSize = total;

    int hashbrown = 0;  
    int coffee = 0;     
    int row = 0, col = 0;

    while (coffee < total)
    {
        result[coffee++] = mat[row][col];

        if (hashbrown == 0) 
        {
            if (col == n - 1)      
            {
                row++;
                hashbrown = 1;
            }
            else if (row == 0)     
            {
                col++;
                hashbrown = 1;
            }
            else
            {
                row--;
                col++;
            }
        }
        else 
        {
            if (row == m - 1)      
            {
                col++;
                hashbrown = 0;
            }
            else if (col == 0)     
            {
                row++;
                hashbrown = 0;
            }
            else
            {
                row++;
                col--;
            }
        }
    }

    return result;
}
//*****************************************************************************
//** 808. Soup Servings                                             leetcode **
//*****************************************************************************

#define MAXM 300 

static double hashbrown[MAXM][MAXM];

static double calculateDP(int i, int j)
{
    return (
        hashbrown[i >= 4 ? i - 4 : 0][j] +
        hashbrown[i >= 3 ? i - 3 : 0][j >= 1 ? j - 1 : 0] +
        hashbrown[i >= 2 ? i - 2 : 0][j >= 2 ? j - 2 : 0] +
        hashbrown[i >= 1 ? i - 1 : 0][j >= 3 ? j - 3 : 0]
    )
}

double soupServings(int n)
{
    if (n > 4800)
        return 1.0;

    int m = (int)ceil(n / 25.0);

    hashbrown[0][0] = 0.5;

    for (int k = 1; k <= m; k++)
    {
        hashbrown[0][k] = 1.0; 
        hashbrown[k][0] = 0.0; 

        for (int j = 1; j <= k; j++)
        {
            hashbrown[j][k] = calculateDP(j, k);
            hashbrown[k][j] = calculateDP(k, j);
        }

        if (hashbrown[k][k] > 1.0 - 1e-5)
            return 1.0;
    }

    return hashbrown[m][m];
}
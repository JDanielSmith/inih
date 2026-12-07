// inih.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <stdlib.h>
#include <assert.h>

#include <iostream>

#include "ini.h"

int main()
{
    //const void* p = malloc(100);
    //free(p);


    auto pMalloc = (int*)malloc(sizeof(int) * 5);
    assert(pMalloc != NULL);
    auto pInts = pMalloc;
    for (int i = 0; i < 5; i++)
        pInts[i] = i +1;
    assert(pInts[2] == 3);

    pInts++; pInts++;
    assert(pInts[0] == 3);
    auto pRealloc = (int*)realloc(pMalloc, sizeof(int) * 5000);
    assert(pRealloc != NULL);
    assert(pMalloc != pRealloc);

    //assert(pInts[0] == 3); // memory has been freed
    //assert(pMalloc[2] == 3); // memory has been freed
    assert(pRealloc[2] == 3);

    free(pRealloc);

    std::cout << "Hello World!\n";
}

// Run program: Ctrl + F5 or Debug > Start Without Debugging menu
// Debug program: F5 or Debug > Start Debugging menu

// Tips for Getting Started: 
//   1. Use the Solution Explorer window to add/manage files
//   2. Use the Team Explorer window to connect to source control
//   3. Use the Output window to see build output and other messages
//   4. Use the Error List window to view errors
//   5. Go to Project > Add New Item to create new code files, or Project > Add Existing Item to add existing code files to the project
//   6. In the future, to open this project again, go to File > Open > Project and select the .sln file

#include <iostream>
using namespace std;

int main() 
{
    int numero;
    cout << "Digite um número: ";
    cin >> numero;
    
    if (numero % 2 == 0) {
      cout << "\nSeu número é par.";
    }
    
    else if (numero % 2 == 1) {
      cout << "\nSeu número é ímpar.";
    }
}
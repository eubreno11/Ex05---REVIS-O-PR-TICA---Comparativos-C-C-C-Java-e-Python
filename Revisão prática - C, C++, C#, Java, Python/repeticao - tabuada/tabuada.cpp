#include <iostream>
using namespace std;

int main()
{
    int num, aux;

    cout << "Tabuada do número: \n";
    cin >> num;

    for(aux=1 ; aux<=10 ; aux++)
        cout<<num<<" * "<<aux<<" = " << num*aux <<endl;

    return 0;
}
#include "complex.h"
#include <iostream>
#include <cmath>
#include <stdexcept>
#include <string>
void show(const char* label, Complex z) {
    std::cout << label << ": " << z.re << (z.im<0?" - ":" + ") << std::abs(z.im) << "i\n";
}
bool eq(Complex a, Complex b) { return std::abs(a.re-b.re)<1e-9 && std::abs(a.im-b.im)<1e-9; }
int main(int argc,char** argv) {
    Complex a{3,2}, b{1,-4};
    show("Add",add(a,b)); show("Subtract",sub(a,b));
    show("Multiply",mul(a,b)); show("Divide",divc(a,b));
    bool zero=false;
    try { divc(a,{0,0}); } catch(const std::invalid_argument&) { zero=true; }
    bool ok=eq(add(a,b),{4,-2}) && eq(sub(a,b),{2,6}) &&
      eq(mul(a,b),{11,-10}) && eq(divc(a,b),{-5.0/17,14.0/17}) && zero;
    std::cout << (ok?"All 5 checks passed":"Test failure") << '\n';
    return ok?0:1;
}

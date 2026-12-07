#include "complex.h"
#include <stdexcept>
Complex add(Complex a, Complex b) { return {a.re+b.re,a.im+b.im}; }
Complex sub(Complex a, Complex b) { return {a.re-b.re,a.im-b.im}; }
Complex mul(Complex a, Complex b) {
    return {a.re*b.re-a.im*b.im,a.re*b.im+a.im*b.re};
}
Complex divc(Complex a, Complex b) {
    double d=b.re*b.re+b.im*b.im;
    if(d==0) throw std::invalid_argument("Division by zero");
    return {(a.re*b.re+a.im*b.im)/d,(a.im*b.re-a.re*b.im)/d};
}

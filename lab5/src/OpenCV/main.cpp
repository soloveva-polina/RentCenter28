#include <opencv2/opencv.hpp>
#include <iostream>
int main(int argc,char** argv) {
    if(argc<4) { std::cerr<<"Usage: face_detection photo cascade result\n"; return 1; }
    cv::Mat image=cv::imread(argv[1]);
    cv::CascadeClassifier detector;
    if(image.empty() || !detector.load(argv[2])) { std::cerr<<"Input error\n"; return 2; }
    cv::Mat gray; cv::cvtColor(image,gray,cv::COLOR_BGR2GRAY); cv::equalizeHist(gray,gray);
    std::vector<cv::Rect> faces;
    detector.detectMultiScale(gray,faces,1.1,2,0,cv::Size(30,30));
    for(auto r:faces) cv::ellipse(image,cv::Point(r.x+r.width/2,r.y+r.height/2),
      cv::Size(r.width/2,r.height/2),0,0,360,cv::Scalar(255,0,255),4);
    if(!cv::imwrite(argv[3],image)) return 3;
    std::cout<<"Detected faces: "<<faces.size()<<"\n";
    return 0;
}

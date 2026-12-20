// The appended Python zip contains the GTK app and its resources.
#include <unistd.h>
#include <stdio.h>
#include <stdlib.h>
#include <limits.h>
int main(int argc, char **argv) {
    char path[PATH_MAX];
    ssize_t n=readlink("/proc/self/exe",path,sizeof(path)-1);
    if(n<0 || n>=PATH_MAX-1) return 1;
    path[n]=0;
    char **args=calloc(argc+3,sizeof(char*));
    if(!args) return 1;
    args[0]="/usr/bin/python3";
    args[1]="-I";
    args[2]=path;
    for(int i=1;i<argc;i++) args[i+2]=argv[i];
    execv(args[0],args);
    perror("Python 3 required");
    return 1;
}

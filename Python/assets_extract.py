from deppth import deppth
import subprocess
import sys
import os

print(sys.argv)
return_code = subprocess.call(r'deppth ex -s "'+os.path.normpath(sys.argv[1])+r'" -t "'+sys.argv[2]+r'"', shell=True)
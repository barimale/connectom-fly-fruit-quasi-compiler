1. Docker
```
docker run -d --name gremlin -p 8182:8182 tinkerpop/gremlin-server:latest
docker run -d --name gremlin -p 8182:8182 -v "${PWD}\gremlin:/opt/gremlin-server/conf" tinkerpop/gremlin-server:latest
docker run -d --name gremlin --cpu-shares=10240 -m 30000m -e JAVA_OPTIONS="-Xms4g -Xmx8g" -p 8182:8182 -v "${PWD}\gremlin:/opt/gremlin-server/conf" tinkerpop/gremlin-server:latest

docker run -d --name neo4j -p 7474:7474 -p 7687:7687 --cpu-shares=10240 -m 30000m  -e NEO4J_AUTH=neo4j/password123 neo4j:latest
```
TODOs

2.1. CQC 1.0
Zastosuj diagram z wikipedii: 
https://pl.wikipedia.org/wiki/Kompilator

2.2. Wpf tips
https://learn.microsoft.com/pl-pl/dotnet/desktop/wpf/controls/progressbar
https://roundwide.com/implementing-system-tray-app-with-wpf-and-mvvm/
multijezycznosc 

przeniesc ladowanie do gremlina do apki na gorna belke
zwiekszyc timeout w serwerze gremlin na 0
dodac walidacje input output reservuar w quickgraph shortest path

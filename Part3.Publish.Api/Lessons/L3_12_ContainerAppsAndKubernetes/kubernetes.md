# Ders 3.12: Kubernetes komutları

Komutları kök klasörde, sırayla çalıştırın. Docker, kind, kubectl ve Helm 4 gerekir. Hepsi yalnızca `kind-city-guide` cluster'ını kullanır.

## 1. Cluster'ı kur

```bash
kind create cluster --name city-guide --config Part3.Publish.Api/Lessons/L3_12_ContainerAppsAndKubernetes/kind.yaml
```

## 2. Helm chart'ı üret

```bash
aspire publish --apphost AppHost/AppHost.csproj -o aspire-output/k8s -- --target kubernetes
```

## 3. İmajı oluştur ve cluster'a kopyala

İki sürüm aynı imajdır. Kubernetes için yeni bir tag, yeni bir sürümdür.

```bash
aspire do build --apphost AppHost/AppHost.csproj -- --target kubernetes
docker tag city-guide:latest city-guide:v1
docker tag city-guide:latest city-guide:v2
kind load docker-image city-guide:v1 --name city-guide
kind load docker-image city-guide:v2 --name city-guide
```

## 4. Kur

Anahtar ve parola standart girdiden gider, chart'ın dosyalarına yazılmaz.

```bash
export CACHE_PASSWORD=$(openssl rand -hex 16)

helm upgrade --install city-guide ./aspire-output/k8s --kube-context kind-city-guide \
  --namespace city-guide --create-namespace -f - <<EOF
parameters:
  city_guide:
    city_guide_image: "city-guide:v1"
secrets:
  cache:
    cache_password: "$CACHE_PASSWORD"
  city_guide:
    cache_password: "$CACHE_PASSWORD"
    openrouter_api_key: "$OPENROUTER_API_KEY"
EOF

kubectl --context kind-city-guide -n city-guide rollout status deployment/city-guide-deployment
```

## 5. Cevap akarken yeni sürümü kur

Birinci terminal:

```bash
curl -N "http://localhost:5080/3-12/slow-answer?seconds=75"
```

İkinci terminal:

```bash
helm upgrade city-guide ./aspire-output/k8s --kube-context kind-city-guide --namespace city-guide \
  --reuse-values --set parameters.city_guide.city_guide_image=city-guide:v2
```

## 6. Redis'i durdur: iki pod da "0/1" olur, ama yeniden başlamaz

```bash
kubectl --context kind-city-guide -n city-guide scale statefulset cache-statefulset --replicas=0
kubectl --context kind-city-guide -n city-guide get pods --watch
```

Geri getirmek için aynı komutu `--replicas=1` ile çalıştırın.

## 7. Temizle

```bash
kind delete cluster --name city-guide
```

`aspire publish`, anahtarı bilgisayarınızda `~/.aspire/deployments` altına düz metin olarak yazar. Bu klasörü paylaşmayın.

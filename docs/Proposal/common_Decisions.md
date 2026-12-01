# 결정 로그 — GRAZE



`D00-DEC` · v1.1 · `Review` · 기획자

## 1. 목적
주요 결정 사항을 기록합니다. 결정이 변경되면 새 항목을 추가하고 이전 항목을 `Deprecated`로 표시합니다. 아직 정하지 않은 것은 [needFix](common_needFix.md)의 "정할 것"에 있습니다.

## 2. 결정
| 번호 | 날짜 | 결정 | 이유 | 버린 대안 | 결정자 | 관련 | 상태 |
|---|---|---|---|---|---|---|---|
| DEC_001 | 2026-11-21 | 기획 문서는 기업용 기획 가이드 기준으로 `docs/Proposal/`에 둔다 | 서비스 출시 · 사업자 등록까지 쓰는 사내 문서, 모든 프로젝트 위치 통일 | 포트폴리오용 문서 | 대표 | [목차](common_Index.md) | `Confirmed` |
| DEC_002 | 2026-11-21 | 고칠 점 · 정할 것은 `needFix.md` 한 곳에 모은다 (Suggestions에서 이름 변경) | 분산 관리 시 결정 주체 · 기한 누락 | 문서마다 따로 적기 | 대표 | [needFix](common_needFix.md) | `Confirmed` |
| DEC_003 | 2026-11-21 | 설정 · 콘텐츠 데이터 원본은 JSON | 코드 · 엔진이 바로 읽고 검증 규칙(JSON Schema)을 붙이기 쉬움 | CSV | 대표 | [목차](common_Index.md) | `Confirmed` |
| DEC_004 | 2026-11-21 | 수익 모델 문서 이름은 "Business Model" (BM 약어 쓰지 않음) | 약어는 신규 참여자가 이해하기 어려움 | BM | 대표 | [Business Model](planner_Monetization.md) | `Confirmed` |
| DEC_005 | 2026-11-21 | 담당은 사람 이름이 아니라 직무(대표 · 기획자 · 디자이너 · 개발자 · QA 테스터 · 운영 매니저)로 적고, 문서마다 책임자 1명 + 협업으로 나눈다 | 실제 회사 문서는 역할 기준 | 개인 기준 표기 (예: "본인 확인") | 대표 | [목차](common_Index.md) | `Confirmed` |
| DEC_006 | 2026-11-21 | 기획서는 사이트에 공개하지 않는다 — GitHub Actions로 `docs/index.html`만 배포 (GitHub Pages) | 수익 · 법무 위험이 담긴 사내 문서 | 저장소 폴더 통째로 공개 | 대표 | [라이브 운영](operator_LiveOps.md) | `Confirmed` |
| DEC_007 | 2026-11-21 | 문서 용어는 "몬스터 · 플레이어"로 통일 (코드 이름은 용어집에 함께 적음) | 기획 · 코드 · 아트가 서로 다른 이름으로 부름 | 코드 이름 그대로 사용 | 대표 | [needFix](common_needFix.md) F-14 | `Confirmed` |

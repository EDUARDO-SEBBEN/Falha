// Integrador opcional para uma cena Three.js com WebGLRenderer.
// A versão Windows usa sondas.bin. Não injete esta grade no passe do cenário estático.
import { LightProbeGridWebGL } from 'three/addons/lighting/LightProbeGridWebGL.js';
export function prepararGrade(renderer, cenario, moveis) {
  const grade = new LightProbeGridWebGL(33, 3, 33, 17, 3, 17);
  grade.position.set(16.5, 1.5, -16.5);
  grade.updateMatrixWorld(true);
  grade.updateBoundingBox();
  grade.bake(renderer, cenario, {cubemapSize: 8, near: 0.045, far: 48});
  moveis.add(grade);
  return {
    desenhar(camera) {
      const auto = renderer.autoClear;
      const fundo = moveis.background;
      try {
        renderer.autoClear = false;
        renderer.clear();
        renderer.render(cenario, camera);
        moveis.background = null;
        renderer.render(moveis, camera);
      } finally {
        moveis.background = fundo;
        renderer.autoClear = auto;
      }
    },
    fechar() { moveis.remove(grade); grade.dispose(); }
  };
}

// Hook PostToolUse (Write|Edit): si se agregó un endpoint ([HttpGet/Post/Put/Patch/Delete]) en un
// controller, le recuerda a Claude que consulte el permiso (skill permisos), escriba los tests del
// Validator e InputPort (skill pruebas-endpoint) y documente el contrato (skill contrato-api).
// Nunca bloquea: ante cualquier error sale en 0. Requiere Node en el PATH.
const { execFileSync } = require('child_process');
const path = require('path');

const HTTP_ATTR = /\[Http(Get|Post|Put|Patch|Delete)\b[^\]]*\]/g;

function count(text) {
  return ((text || '').match(HTTP_ATTR) || []).length;
}

// Contenido del archivo en HEAD; vacío si es nuevo, no está versionado o no hay git.
function headContent(projectDir, filePath) {
  try {
    const rel = path.relative(projectDir, filePath).split(path.sep).join('/');
    return execFileSync('git', ['show', `HEAD:${rel}`], {
      cwd: projectDir,
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'ignore'],
    });
  } catch {
    return '';
  }
}

let raw = '';
process.stdin.setEncoding('utf8');
process.stdin.on('data', (chunk) => (raw += chunk));
process.stdin.on('end', () => {
  try {
    const payload = JSON.parse(raw);
    const input = payload.tool_input || {};
    const filePath = input.file_path || '';

    // Cualquier .cs bajo una carpeta Controllers (incluye subcarpetas).
    if (!/[\\/]Controllers[\\/](.+[\\/])?[^\\/]+\.cs$/i.test(filePath)) return;

    const projectDir = process.env.CLAUDE_PROJECT_DIR || payload.cwd || process.cwd();
    let added = 0;
    let newText = '';

    if (payload.tool_name === 'Edit') {
      newText = input.new_string || '';
      added = count(newText) - count(input.old_string);
    } else if (payload.tool_name === 'Write') {
      newText = input.content || '';
      added = count(newText) - count(headContent(projectDir, filePath));
    }

    if (added <= 0) return;

    const attrs = [...new Set(newText.match(HTTP_ATTR) || [])].slice(0, 10).join(', ');
    const file = path.basename(filePath);

    const context = [
      `Se detectaron ${added} endpoint(s) nuevo(s) en ${file} (${attrs}).`,
      'Antes de dar el endpoint por terminado:',
      '1. Carga la skill `permisos` y sigue su paso 0: CONSULTA al usuario con AskUserQuestion qué permiso',
      '   lleva el [HasPermission], verificando que exista (Permissions.cs + migración que lo siembra) y',
      '   proponiendo reutilizar uno existente o crear uno nuevo. No elijas el permiso por tu cuenta.',
      '2. Comprueba que el controller solo llama al Interactor (skill `arquitectura`): nada de lógica.',
      '3. Carga la skill `pruebas-endpoint`, escribe los tests del Validator y del InputPort y córrelos.',
      '4. Documenta el contrato para el front y el CHANGELOG (skill `contrato-api`).',
      'Si ya hiciste todo esto para este endpoint en esta conversación, ignora este aviso.',
    ].join('\n');

    process.stdout.write(
      JSON.stringify({
        systemMessage: `Endpoint nuevo en ${file}: toca confirmar permiso, tests y documentación.`,
        hookSpecificOutput: { hookEventName: 'PostToolUse', additionalContext: context },
      })
    );
  } catch {
    // Silencioso: un hook de recordatorio no debe romper la edición.
  }
});

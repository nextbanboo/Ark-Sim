// Writes the game's types to a list (classes, fields, methods, parameters, constants, full names), used to generate the C# skeleton and to read memory snapshots.
// One per line, tab separated: C class / I interface / G generic parameter / F field / M method. Nested classes are joined with +.
#include "il2.h"
#include "query.h"
#include <cstring>
#include <set>
using namespace il2; using J = nlohmann::json;
#define Y(r,n,a) static auto n = (r(*)a)GetProcAddress(GA, "il2cpp_" #n);
static std::string clean(std::string s) { std::string r; for (char c : s) { if (c == '\t') r += "\\t"; else if (c == '\n') r += "\\n"; else if (c == '\r') r += "\\r"; else if (c == '\\') r += "\\\\"; else r += c; } return r; }
static std::string tn(T t) { char* s = type_get_name(t); std::string r = s; il2::free(s); return r; }
static std::string gen(O arr) { // Generic parameter: name:attributes:constraint,constraint
  std::string r; if (!arr) return r; int n = array_length(arr); static M at = mth(cls("System.Type"), "get_GenericParameterAttributes", 0), co = mth(cls("System.Type"), "GetGenericParameterConstraints", 0);
  for (int i = 0; i < n; i++) { O t = ((O*)((char*)arr + 32))[i]; if (i) r += ";"; r += text(call(t, "get_Name")); int a = 0; try { a = unbox<int>(call(t, "get_GenericParameterAttributes")); } catch (std::exception&) { a = -1; } r += ":" + std::to_string(a) + ":";
    try { O c = call(t, "GetGenericParameterConstraints"); for (int j = 0; c && j < (int)array_length(c); j++) { if (j) r += ","; r += show(((O*)((char*)c + 32))[j]); } } catch (std::exception& e) { r += "?"; } }
  return r;
}
void dumpTypes(const J& q) {
  Y(int, class_get_flags, (K)) Y(K, class_get_interfaces, (K, void**)) Y(const char*, method_get_param_name, (M, uint32_t)) Y(bool, method_is_generic, (M)) Y(bool, class_is_generic, (K)) Y(O, method_get_object, (M, K)) Y(int, type_get_type, (T))
  std::set<std::string> skip; if (q.contains("skip")) for (auto& s : q["skip"]) skip.insert(s.get<std::string>());
  FILE* f = fopen(q.at("out").get<std::string>().c_str(), "wb"); if (!f) fail("cannot write the file"); size_t n; void** a = domain_get_assemblies(domain_get(), &n); int cnt = 0;
  for (size_t i = 0; i < n; i++) { void* im = assembly_get_image(a[i]); std::string in = image_get_name(im); size_t c = image_get_class_count(im); fprintf(f, "A\t%s\t%d\n", in.c_str(), (int)c); if (skip.count(in)) continue;
    for (size_t j = 0; j < c; j++) { K k = image_get_class(im, j); if (!k) continue; std::string cn = cname(k); if (cn[0] == '<' && cn.find("PrivateImplementationDetails") != std::string::npos) continue; K p = class_get_parent(k); cnt++;
      fprintf(f, "C\t%s\t%d\t%d\t%s\n", clean(cn).c_str(), class_get_flags(k), class_is_enum(k) ? 2 : class_is_valuetype(k) ? 1 : 0, p ? tn(class_get_type(p)).c_str() : "");
      void* it = nullptr; for (K b; (b = class_get_interfaces(k, &it));) fprintf(f, "I\t%s\n", tn(class_get_type(b)).c_str());
      if (class_is_generic(k)) { std::string g; try { g = gen(call(type_get_object(class_get_type(k)), "GetGenericArguments")); } catch (std::exception& e) { g = std::string("!") + e.what(); } fprintf(f, "G\t%s\n", clean(g).c_str()); }
      it = nullptr; for (F x; (x = class_get_fields(k, &it));) { const char* fnm = field_get_name(x); if (!strncmp(fnm, "__Hotfix", 8) || !strncmp(fnm, "_c__Hotfix", 10)) continue; int fl = field_get_flags(x); std::string v; T t = field_get_type(x);
        if (fl & 0x40) { int ty = type_get_type(t); int64_t b = 0; field_static_get_value(x, &b); char w[64]; if (ty == 0x11) ty = type_get_type(field_get_type(fld(class_from_type(t), "value__")));
          switch (ty) { case 2: v = (b & 1) ? "true" : "false"; break; case 3: v = std::to_string((uint16_t)b); break; case 4: v = std::to_string((int8_t)b); break; case 5: v = std::to_string((uint8_t)b); break; case 6: v = std::to_string((int16_t)b); break; case 7: v = std::to_string((uint16_t)b); break; case 8: v = std::to_string((int32_t)b); break; case 9: v = std::to_string((uint32_t)b); break; case 10: v = std::to_string(b); break; case 11: v = std::to_string((uint64_t)b); break; case 12: { float z; memcpy(&z, &b, 4); snprintf(w, 64, "%.9g", z); v = w; } break; case 13: { double z; memcpy(&z, &b, 8); snprintf(w, 64, "%.17g", z); v = w; } break; case 14: v = "\"" + clean(text((O)b)) + "\""; break; default: v = "?"; } }
        fprintf(f, "F\t%s\t%s\t%d\t%d\t%s\n", clean(fnm).c_str(), tn(t).c_str(), fl, (int)field_get_offset(x), v.c_str()); }
      it = nullptr; for (M m; (m = class_get_methods(k, &it));) { const char* mn = method_get_name(m); if (strstr(mn, "xLuaBaseProxy")) continue; uint32_t ifl = 0, fl = method_get_flags(m, &ifl); std::string ps, g; int pc = method_get_param_count(m); for (int z = 0; z < pc; z++) { T t = method_get_param(m, z); if (z) ps += "|"; const char* pn = method_get_param_name(m, z); static auto attrs = (uint32_t(*)(T))GetProcAddress(GA, "il2cpp_type_get_attrs"); ps += std::to_string(attrs(t)) + " " + tn(t) + " " + (pn && *pn ? pn : "P" + std::to_string(z)); }
        if (method_is_generic(m)) { try { g = gen(call(method_get_object(m, k), "GetGenericArguments")); } catch (std::exception& e) { g = std::string("!") + e.what(); } }
        void* ad = addr(m); fprintf(f, "M\t%s\t%x\t%d\t%d\t%s\t%s\t%s\n", clean(mn).c_str(), ad ? (uint32_t)((char*)ad - (char*)GA) : 0, fl, ifl, tn(method_get_return_type(m)).c_str(), ps.c_str(), clean(g).c_str()); }
    } }
  fclose(f); log("%d types listed", cnt);
}

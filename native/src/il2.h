// Thin wrapper over the il2cpp runtime: find classes, methods and fields by name, call them, and turn managed exceptions into C++ exceptions.
#pragma once
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <functional>
#include <initializer_list>
#include <map>
#include <stdexcept>
#include <string>
#include <unordered_map>
#include <vector>
struct Il2Obj { void* klass; void* monitor; };
typedef Il2Obj* O; typedef void *K, *M, *F, *T;
#define IL2_API(X) \
 X(void,add_internal_call,(const char*,void*)) X(void*,resolve_icall,(const char*)) X(void*,domain_get,()) X(void**,domain_get_assemblies,(void*,size_t*)) \
 X(void*,assembly_get_image,(void*)) X(const char*,image_get_name,(void*)) X(size_t,image_get_class_count,(void*)) X(K,image_get_class,(void*,size_t)) \
 X(K,class_from_name,(void*,const char*,const char*)) X(K,class_get_nested_types,(K,void**)) X(const char*,class_get_name,(K)) X(const char*,class_get_namespace,(K)) \
 X(K,class_get_declaring_type,(K)) X(K,class_get_parent,(K)) X(M,class_get_methods,(K,void**)) X(F,class_get_fields,(K,void**)) X(F,class_get_field_from_name,(K,const char*)) \
 X(K,class_get_element_class,(K)) X(bool,class_is_valuetype,(K)) X(bool,class_is_enum,(K)) X(T,class_get_type,(K)) X(K,class_from_type,(T)) X(bool,class_is_assignable_from,(K,K)) X(int32_t,class_value_size,(K,uint32_t*)) \
 X(const char*,method_get_name,(M)) X(uint32_t,method_get_param_count,(M)) X(T,method_get_param,(M,uint32_t)) X(uint32_t,method_get_flags,(M,uint32_t*)) X(T,method_get_return_type,(M)) X(K,method_get_class,(M)) \
 X(size_t,field_get_offset,(F)) X(T,field_get_type,(F)) X(const char*,field_get_name,(F)) X(int,field_get_flags,(F)) X(void,field_static_get_value,(F,void*)) X(void,field_static_set_value,(F,void*)) X(void,field_set_value,(O,F,void*)) \
 X(O,object_new,(K)) X(K,object_get_class,(O)) X(M,object_get_virtual_method,(O,M)) X(void*,object_unbox,(O)) X(O,value_box,(K,void*)) X(void,runtime_object_init,(O)) X(void,runtime_class_init,(K)) \
 X(O,runtime_invoke,(M,void*,void**,O*)) X(O,string_new,(const char*)) X(int32_t,string_length,(O)) X(wchar_t*,string_chars,(O)) X(O,array_new,(K,size_t)) X(uint32_t,array_length,(O)) \
 X(O,type_get_object,(T)) X(char*,type_get_name,(T)) X(void,free,(void*)) X(uint32_t,gchandle_new,(O,bool)) X(void,format_exception,(O,char*,int)) X(void,format_stack_trace,(O,char*,int)) \
 X(void,gc_disable,()) X(void,gc_enable,()) X(void,gc_collect,(int)) X(int64_t,gc_get_used_size,()) X(void*,class_get_image,(K))
namespace il2 {
#define X(r,n,a) extern r(*n)a;
IL2_API(X)
#undef X
extern HMODULE GA;
void load(HMODULE ga);
const char* tr(const char* en); // The same message in the chosen output language (lang.cpp)
void log(const char* f, ...);
[[noreturn]] void fail(const char* f, ...);
K cls(const char* full);                                     // "Ns.Outer+Inner"
K tryCls(const char* full);
std::string cname(K k);
M tryMth(K k, const char* name, int argc = -1, const char* sig = nullptr); // sig: fragments of the parameter type names, comma separated; the first few are enough
M mth(K k, const char* name, int argc = -1, const char* sig = nullptr);
O inv(M m, void* self, std::initializer_list<void*> a = {});
O call(O obj, const char* name, std::initializer_list<void*> a = {}, const char* sig = nullptr); // Virtual call
O scall(const char* klass, const char* name, std::initializer_list<void*> a = {}, const char* sig = nullptr);
O str(const std::string& s);
std::string text(O s);
std::string show(O o);                                       // ToString()
F fld(K k, const char* name);
template <class V> V& at(O o, const char* name) { return *(V*)((char*)o + field_get_offset(fld(o->klass ? object_get_class(o) : nullptr, name))); }
template <class V> V sget(const char* klass, const char* name) { V v{}; K k = cls(klass); runtime_class_init(k); field_static_get_value(fld(k, name), &v); return v; }
void sset(const char* klass, const char* name, void* value); // Pass the object itself for reference types and the address for value types
template <class V> V unbox(O o) { if (!o) fail("unboxing null"); return *(V*)object_unbox(o); }
O make(const char* klass, bool ctor = true);
O typeOf(const char* klass);
O singleton(const char* klass);                              // Singleton<T>.instance
O keep(O o);                                                 // Pin it so it is not collected
void* addr(M m);
}
